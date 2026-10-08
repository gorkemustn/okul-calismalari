// Değişken Tanımlama: const, let

// 'const' ile tanımlanan değişkenlerin değeri sonradan değiştirilemez.
// Genellikle değeri değişmeyecek veriler için tercih edilir.
const tournamentName = "Antalya Gençlik Kupası";
const teamCount = 8;
const isKnockout = true;

// 'let' ile tanımlanan değişkenlerin değeri sonradan değiştirilebilir.
let output = "";
let currentStage = "Grup Aşaması";
currentStage = "Çeyrek Final"; // Değerini güncelleyebiliriz.

// Diğer Temel Veri Tipleri
const champion = null; // Değişkenin bilinçli olarak boş bırakıldığını belirtir.
let finalDate; // Değer atanmamış bir değişken varsayılan olarak 'undefined' olur.

// Daha Karmaşık Veri Yapıları
const teams = ["Kartallar", "Aslanlar", "Kaplanlar", "Şimşekler"]; // Turnuvadaki takımların listesi (dizi).
const team = {
  tname: "Kartallar",
  tpoints: 9,
  tisQualified: true,
  stadium: { // İç içe nesne (Nested Object)
    name: "Akdeniz Stadyumu",
    city: "Antalya",
  },
  players: ["Ahmet", "Mehmet", "Can"], // Nesne içinde bir dizi
};

// Modern Yöntem: Template Literals (``) ile string oluşturma
// Bu yöntem, '+' ile string birleştirmekten daha okunaklı ve kullanışlıdır.
output = `Tournament: ${tournamentName}\nTeam Count: ${teamCount}\nIs Knockout: ${isKnockout}\nCurrent Stage: ${currentStage}\nChampion: ${champion}\nFinal Date: ${finalDate}\nTeams: ${teams.join(", ")}\nTeam Info: ${JSON.stringify(team, null, 2)}`;

// Sonucu HTML elementine yazdır. Bu satırın çalışması için HTML'de 'variablesOutput' id'li bir element olmalıdır.
const outputElement = document.getElementById("variablesOutput");
if (outputElement) {
  outputElement.textContent = output;
}
