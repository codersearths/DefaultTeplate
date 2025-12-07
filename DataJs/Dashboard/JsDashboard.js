
$(document).ready(function () {
    BindDashboard(0);
});


async function BindDashboard(spmode) {
    recaptchaToken = await getRecaptchaToken("global");
    showloader();
    var type = 0; 
    var days = 0;
    $.ajax({
        url: '/Dashboard/api/Dashboard/DashboardSearch',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify({
            "org_id": -1,
            "emp_id": 0,
            "type": type,
            "days": days,
            "spmode": spmode
        }),
        dataType: 'json',
        async: false,
        success: function (response) {
            hideloader();
            if (response == null || response == "") {
                //toastr["error"]("Something went wrong. Please try again.");
                return false;
            }
            var Table = response.Table;
            var Table1 = response.Table1;
            var Table2 = response.Table2;
            if (Table.length > 0) {
                bindTable(Table);
                bindMap(Table);
            }
            if (Table1.length > 0) {
                $('#h_total_media_file').text(Table1[0].totalmedia);
                $('#h_total_playlist').text(Table1[0].totalplaylist);
                $('#h_offline_screen').text(Table1[0].oflineScreen);
                $('#txt_total_live_screen').text(Table1[0].liveScreen);
                $('#h_total_screen').text(Table1[0].totalScreen);
                new Chart(document.getElementById('deviceStatusChart'), {
                    type: 'doughnut',
                    data: {
                        labels: ['Online', 'Offline'],
                        datasets: [{ data: [Table1[0].liveScreen, Table1[0].oflineScreen], backgroundColor: ['#28a745', '#dc3545'] }]
                    },
                    options: { plugins: { legend: { position: 'bottom' } } }
                });
            }
            if (Table2.length > 0) {
                BindChartPlaylistLayout(Table2);
            }

        },
        error: function (xhr, status, error) {
            hideloader();
            let response = xhr.responseJSON;
            toastr["error"](response && response.message ? response.message : "Something went wrong. Please try again.");
        }
    });
}

function BindChartPlaylistLayout(data) {
    let playlists = [...new Set(data.map(x => x.playlist))];
    let layouts = [...new Set(data.map(x => x.layout))];

    function stringToColor(str) {
        let hash = 0;
        for (let i = 0; i < str.length; i++) {
            hash = str.charCodeAt(i) + ((hash << 5) - hash);
        }
        let hue = Math.abs(hash) % 360;
        return `hsl(${hue}, 70%, 55%)`;
    }
    function shadeColor(color, percent) {
        let f = parseInt(color.slice(1), 16),
            t = percent < 0 ? 0 : 255,
            p = percent < 0 ? percent * -1 : percent,
            R = f >> 16,
            G = f >> 8 & 0x00FF,
            B = f & 0x0000FF;

        return "#" + (0x1000000 +
            (Math.round((t - R) * p) + R) * 0x10000 +
            (Math.round((t - G) * p) + G) * 0x100 +
            (Math.round((t - B) * p) + B)
        ).toString(16).slice(1);
    }

    let datasets = layouts.map((layout, i) => {
        return {
            label: layout,
            data: playlists.map(pl => {
                let item = data.find(x => x.playlist === pl && x.layout === layout);
                return item ? item.times : 0;
            }),
            backgroundColor: shadeColor(stringToColor(layout),
                i * 0.25
            ),
            borderWidth: 1
        };
    });
    new Chart(document.getElementById('topMediaChart'), {
        type: 'bar',
        data: {
            labels: playlists, 
            datasets: datasets
        },
        options: {
            responsive: true,
            plugins: {
                tooltip: {
                    callbacks: {
                        label: function (context) {
                            return context.dataset.label + ": " + context.raw + " Times";
                        }
                    }
                }
            },
            scales: {
                x: { stacked: true },
                y: { stacked: true, beginAtZero: true }
            }
        }
    });
}

function bindTable(data) {
    let tbody = document.getElementById("tbl_screendashboard");
    tbody.innerHTML = "";

    data.forEach((item, index) => {
        let statusBadge = item.StatusName === "Online"
            ? `<span class="badge bg-success">Online</span>`
            : `<span class="badge bg-danger">Offline</span>`;

        let row = `
            <tr>
                <td>${index + 1}</td>
                <td>${item.ScreenName}</td>
                <td>${item.Playing}</td>
                <td>${statusBadge}</td>
                <td>${item.LastResponse}</td>
                <td>${shortText(item.Location)}</td>
            </tr>
        `;
        tbody.innerHTML += row;
    });
}
//function bindMap(data) {    
//    const map = L.map('map').setView([22.9734, 78.6569], 5);
//    L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
//        maxZoom: 60,
//        attribution: '&copy; OpenStreetMap contributors'
//    }).addTo(map);
//    const validData = data.filter(s => {
//        const lat = parseFloat(s.Latitude);
//        const lon = parseFloat(s.Longitude);
//        return (
//            s.Latitude && s.Longitude &&
//            s.Latitude !== '-' && s.Longitude !== '-' &&
//            !isNaN(lat) && !isNaN(lon)
//        );
//    });
//    const grouped = {};
//    validData.forEach(s => {
//        const key = `${s.Latitude},${s.Longitude}`;
//        if (!grouped[key]) grouped[key] = [];
//        grouped[key].push(s);
//    });
//    const markers = [];
//    Object.entries(grouped).forEach(([coords, screensAtLoc]) => {
//        const [lat, lon] = coords.split(',').map(Number);
//        let popupContent = `<b>📍 ${screensAtLoc.length} Screen(s) </b><br><hr style="margin:4px 0;">`;
//        screensAtLoc.forEach(s => {
//            popupContent += `
//            <b>${s.ScreenName}</b><br>
//            Playlist: ${s.Playing}<br>
//            Status: <span style="color:${s.StatusName === 'Online' ? 'green' : 'red'}">${s.StatusName}</span><br>
//            Location: ${s.Location}<br>
//            <hr style="margin:4px 0;">
//        `;
//        });
//        const marker = L.marker([lat, lon]).addTo(map);
//        marker.bindPopup(popupContent);
//        markers.push(marker);
//    });
//    if (markers.length > 0) {
//        const group = new L.featureGroup(markers);
//        map.fitBounds(group.getBounds().pad(0.3));
//    }
//}

function bindMap(data) {
    const map = L.map('map').setView([22.9734, 78.6569], 5);

    L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
        maxZoom: 18,
        attribution: '&copy; OpenStreetMap contributors'
    }).addTo(map);

    const validData = data.filter(s => {
        const lat = parseFloat(s.Latitude);
        const lon = parseFloat(s.Longitude);
        return (
            s.Latitude && s.Longitude &&
            s.Latitude !== '-' && s.Longitude !== '-' &&
            !isNaN(lat) && !isNaN(lon)
        );
    });

    // ⭐ USE CLUSTER GROUP
    const markerCluster = L.markerClusterGroup();

    const grouped = {};
    validData.forEach(s => {
        const key = `${s.Latitude},${s.Longitude}`;
        if (!grouped[key]) grouped[key] = [];
        grouped[key].push(s);
    });

    Object.entries(grouped).forEach(([coords, screensAtLoc]) => {
        const [lat, lon] = coords.split(',').map(Number);

        let popupContent = `<b>📍 ${screensAtLoc.length} Screen(s)</b><br><hr>`;
        screensAtLoc.forEach(s => {
            popupContent += `
                <b>${s.ScreenName}</b><br>
                Playlist: ${s.Playing}<br>
                Status: <span style="color:${s.StatusName === 'Online' ? 'green' : 'red'}">
                ${s.StatusName}</span><br>
                Location: ${s.Location}<br>
                <hr>
            `;
        });

        const marker = L.marker([lat, lon]);
        marker.bindPopup(popupContent);

        markerCluster.addLayer(marker); // ⭐ ADD TO CLUSTER
    });

    map.addLayer(markerCluster);

    if (markerCluster.getLayers().length > 0) {
        map.fitBounds(markerCluster.getBounds().pad(0.3));
    }
}


function shortText(text, max = 15) {
    if (!text) return "";
    if (text.length <= max) return text;

    const short = text.substring(0, max) + "... ";
    const full = text;

    return `
        <span class="short-text">${short}</span>
        <span class="full-text" style="display:none;">${full}</span>
        <a href="javascript:void(0)" class="toggle-text" onclick="toggleText(this)">Read More</a>
    `;
}

function toggleText(el) {
    const shortText = el.parentElement.querySelector(".short-text");
    const fullText = el.parentElement.querySelector(".full-text");

    if (fullText.style.display === "none") {
        fullText.style.display = "inline";
        shortText.style.display = "none";
        el.textContent = "Read Less";
    } else {
        fullText.style.display = "none";
        shortText.style.display = "inline";
        el.textContent = "Read More";
    }
}
