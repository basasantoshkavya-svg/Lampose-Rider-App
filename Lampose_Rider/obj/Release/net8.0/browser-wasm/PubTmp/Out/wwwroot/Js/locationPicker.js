//js/locationPicker.js
//var map;
//var marker;
//var dotnetRef;

//function initLocationMap(dotnetHelper) {

//    dotnetRef = dotnetHelper;

//    map = L.map('map').setView([17.3850, 78.4867], 13);

//    L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
//        attribution: '© OpenStreetMap'
//    }).addTo(map);

//    map.on('click', function (e) {

//        setMarker(e.latlng.lat, e.latlng.lng);
//        reverseGeocode(e.latlng.lat, e.latlng.lng);

//    });
//}

//function setMarker(lat, lng) {

//    if (marker) {

//        marker.setLatLng([lat, lng]);

//    }
//    else {

//        marker = L.marker([lat, lng], { draggable: true }).addTo(map);

//        marker.on('dragend', function () {

//            var pos = marker.getLatLng();
//            reverseGeocode(pos.lat, pos.lng);

//        });
//    }

//    map.setView([lat, lng], 16);
//}

//function reverseGeocode(lat, lng) {

//    fetch(`https://nominatim.openstreetmap.org/reverse?format=json&lat=${lat}&lon=${lng}`)
//        .then(res => res.json())
//        .then(data => {

//            var address = data.display_name;

//            dotnetRef.invokeMethodAsync(
//                "ReceiveLocation",
//                lat,
//                lng,
//                address
//            );

//        });
//}

//function searchLocation(query) {

//    fetch(`https://nominatim.openstreetmap.org/search?format=json&q=${query}`)
//        .then(res => res.json())
//        .then(data => {

//            if (data.length > 0) {

//                var lat = data[0].lat;
//                var lon = data[0].lon;

//                setMarker(lat, lon);
//                reverseGeocode(lat, lon);

//            }

//        });
//}

function getCurrentLocation() {

    if (!navigator.geolocation) {

        dotnetRef.invokeMethodAsync(
            "LocationError",
            "Geolocation not supported in this browser"
        );

        return;
    }

    navigator.geolocation.getCurrentPosition(

        function (pos) {

            var lat = pos.coords.latitude;
            var lng = pos.coords.longitude;

            setMarker(lat, lng);
            reverseGeocode(lat, lng);

        },

        function (error) {

            if (error.code === 1) {

                dotnetRef.invokeMethodAsync(
                    "LocationError",
                    "Location permission denied. Please enable location access in your browser."
                );

            }
            else {

                dotnetRef.invokeMethodAsync(
                    "LocationError",
                    "Unable to get your location"
                );

            }

        }

    );
}

var map;
var marker;
var dotnetRef;

function initLocationMap(dotnetHelper) {

    console.log("Map Init Called");

    dotnetRef = dotnetHelper;

    var mapDiv = document.getElementById("map");

    if (!mapDiv) {

        console.log("MAP DIV NOT FOUND");

        return;
    }

    map = L.map('map').setView([17.3850, 78.4867], 13);

    L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {

        attribution: '© OpenStreetMap'

    }).addTo(map);

}

function setMarker(lat, lng) {

    if (marker) {

        marker.setLatLng([lat, lng]);

    }
    else {

        marker = L.marker([lat, lng], { draggable: true }).addTo(map);

        marker.on('dragend', function () {

            var pos = marker.getLatLng();

            reverseGeocode(pos.lat, pos.lng);

        });

    }

    map.setView([lat, lng], 16);

}

window.reverseGeocode = async function (
    lat,
    lng,
    dotnetHelper) {

    try {

        const response =
            await fetch(
                `https://nominatim.openstreetmap.org/reverse?format=json&lat=${lat}&lon=${lng}&addressdetails=1`
            );

        const data =
            await response.json();

        var a = data.address || {};

        var address =
            data.display_name || "";

        var landmark =
            a.road ||
            a.neighbourhood ||
            a.building ||
            a.shop ||
            "";

        var area =
            a.suburb ||
            a.city_district ||
            a.neighbourhood ||
            a.village ||
            "";

        var city =
            a.city ||
            a.town ||
            a.municipality ||
            a.county ||
            "";

        var pincode =
            a.postcode ||
            "";

        if (dotnetHelper) {

            await dotnetHelper.invokeMethodAsync(
                "ReceiveRestaurantLocation",
                lat,
                lng,
                address,
                landmark,
                area,
                city,
                pincode
            );
        }

    }
    catch (e) {

        console.log("REVERSE GEOCODE ERROR :", e);
    }
}

function searchLocation(query) {

    fetch(`https://nominatim.openstreetmap.org/search?format=json&q=${query}`)
        .then(res => res.json())
        .then(data => {

            if (data.length > 0) {

                var lat = data[0].lat;
                var lon = data[0].lon;

                setMarker(lat, lon);

                reverseGeocode(lat, lon);

            }

        });

}

//function getCurrentLocation() {

//    return new Promise((resolve, reject) => {

//        if (!navigator.geolocation) {

//            reject("Geolocation is not supported");

//            return;
//        }

//        navigator.geolocation.getCurrentPosition(

//            function (position) {

//                console.log("LAT :", position.coords.latitude);
//                console.log("LONG :", position.coords.longitude);

//                resolve({
//                    latitude: position.coords.latitude,
//                    longitude: position.coords.longitude
//                });
//            },

//            function (error) {

//                console.log("LOCATION ERROR :", error);

//                reject(error.message);
//            },

//            {
//                enableHighAccuracy: true,
//                timeout: 20000,
//                maximumAge: 60000
//            }
//        );
//    });
//}

window.getCurrentLocation = function () {

    return new Promise((resolve, reject) => {

        if (!navigator.geolocation) {

            reject("Geolocation is not supported");

            return;
        }

        navigator.geolocation.getCurrentPosition(

            function (position) {

                console.log("LAT :", position.coords.latitude);
                console.log("LONG :", position.coords.longitude);

                resolve({
                    latitude: position.coords.latitude,
                    longitude: position.coords.longitude
                });
            },

            function (error) {

                console.log("LOCATION ERROR :", error);

                reject(error.message);
            },

            {
                enableHighAccuracy: true,
                timeout: 20000,
                maximumAge: 60000
            }
        );
    });
}
function startLiveLocationTracking(dotnetHelper) {

    if (!navigator.geolocation) {

        console.log("Geolocation not supported");

        return;
    }

    navigator.geolocation.watchPosition(

        function (position) {

            const latitude = position.coords.latitude;
            const longitude = position.coords.longitude;

            console.log("LIVE LAT :", latitude);
            console.log("LIVE LNG :", longitude);

            dotnetHelper.invokeMethodAsync(
                "UpdateLiveLocation",
                latitude,
                longitude
            );
        },

        function (error) {

            console.log("LOCATION ERROR :", error);
        },

        {
            enableHighAccuracy: true,
            timeout: 20000,
            maximumAge: 5000
        }
    );
}

window.startLiveLocationTracking = startLiveLocationTracking;