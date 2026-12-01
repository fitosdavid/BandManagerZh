let banner = document.getElementById("banner");
let szoveg = document.createElement("p");
szoveg.innerText = "Fesztivál 2026 – Élő adatbázis-kapcsolat:";
let kep = document.createElement("img");
kep.src = "https://picsum.photos/250/120";
banner.appendChild(szoveg);
banner.appendChild(kep);



document.getElementById("megjelenitoGomb").addEventListener("click", _ => {
    fetch("api/band")
        .then(v => v.json())
        .then(o => {
            let tbody = document.getElementById("tb_bandak");
            tbody.innerHTML = "";

            for (var i = 0; i < o.length; i++) {
                var sor = document.createElement("tr");
                sor.innerHTML = `
                    <td>${o[i].bandId}</td>
                    <td>${o[i].name}</td>
                    <td>${o[i].genre}</td>
                    <td>${o[i].formationYear}</td>
                    <td>${o[i].country}</td>
                    <td>${o[i].isActive}</td>
                `;
                tbody.appendChild(sor);
            }
        });
});



document.getElementById("ujBandaGomb").addEventListener("click", _ => {
    var bandData = {
        "name": document.getElementById("nev").value,
        "genre": document.getElementById("mufaj").value,
        "formationYear": Number(document.getElementById("ev").value),
        "country": document.getElementById("orszag").value,
        "isActive": document.getElementById("aktiv").checked
    };

    fetch("api/band", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(bandData)
    }).then(v => {
        if (v.ok) {
            alert("Sikeres rögzítés!");
        } else {
            alert("Hiba történt!");
        }
    });
});




