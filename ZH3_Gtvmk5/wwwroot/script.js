let lista = [];

document.addEventListener("DOMContentLoaded", () => {
    betoltes();
    document.getElementById("szuro").addEventListener("input", megjelenites);
    document.getElementById("hozzaad").addEventListener("click", hozzaadas);
});

function betoltes() {
    fetch("/api/bookmarks")
        .then(response => response.json())
        .then(adatok => {
            lista = adatok;
            megjelenites();
        });
}

function megjelenites() {
    let szuro = document.getElementById("szuro").value.toLowerCase();
    let tabla = document.getElementById("tabla");
    tabla.innerHTML = "";
    for (let i = 0; i < lista.length; i++) {
        if (!lista[i].title.toLowerCase().includes(szuro)) {
            continue;
        }
        // Regex: a webhely nevének kinyerése a webcímből
        let talalat = lista[i].url.match(/^https?:\/\/([^\/]+)/);
        let webhely = "";
        if (talalat != null) {
            webhely = talalat[1];
        }

        let sor = document.createElement("tr");
        sor.innerHTML =
            "<td>" + lista[i].bookmarkId + "</td>" +
            "<td>" + lista[i].title + "</td>" +
            "<td>" + lista[i].url + "</td>" +
            "<td>" + webhely + "</td>" +
            "<td>" + (lista[i].category || "") + "</td>" +
            "<td>" + (lista[i].createdAt || "") + "</td>" +
            "<td><button onclick='modositas(" + i + ")'>Átnevez</button></td>" +
            "<td><button onclick='torles(" + lista[i].bookmarkId + ")'>Törlés</button></td>";
        tabla.appendChild(sor);
    }
}

function hozzaadas() {
    let kategoria = document.getElementById("kategoria").value;
    if (kategoria == "") {
        kategoria = null;
    }
    let uj = {
        title: document.getElementById("cim").value,
        url: document.getElementById("url").value,
        category: kategoria,
        createdAt: new Date()
    };
    fetch("/api/bookmarks", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(uj)
    })
        .then(response => {
            if (response.ok) {
                alert("Siker");
                betoltes();
            } else {
                alert("Kudarc");
            }
        });
}

function modositas(i) {
    let ujCim = prompt("Új cím:", lista[i].title);
    if (ujCim == null || ujCim == "") {
        return;
    }
    let modositott = {
        title: ujCim,
        url: lista[i].url,
        category: lista[i].category,
        createdAt: lista[i].createdAt
    };
    fetch("/api/bookmarks/" + lista[i].bookmarkId, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(modositott)
    })
        .then(response => {
            if (response.ok) {
                alert("Siker");
                betoltes();
            } else {
                alert("Kudarc");
            }
        });
}

function torles(id) {
    fetch("/api/bookmarks/" + id, { method: "DELETE" })
        .then(response => {
            if (response.ok) {
                alert("Siker");
                betoltes();
            } else {
                alert("Kudarc");
            }
        });
}
