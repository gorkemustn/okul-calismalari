// if - else yapısı
let teamPoints = 7;

if (teamPoints >= 9) {
  console.log("Grup lideri!"); // 9 puan ve üzeri
} else if (teamPoints >= 6) {
  console.log("Üst tura yükseldi!"); // 6-8 puan arası
} else {
  console.log("Elendi!"); // 6 puan altı
}

// switch-case yapısı
let matchResult = "Galibiyet";

switch (matchResult) {
  case "Galibiyet":
    console.log("Takım 3 puan aldı"); // Galibiyet
    break;
  case "Beraberlik":
    console.log("Takım 1 puan aldı"); // Beraberlik
    break;
  default:
    console.log("Takım puan alamadı"); // Mağlubiyet
}
