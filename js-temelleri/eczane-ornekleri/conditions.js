// if - else yapısı
let stockCount = 35;

if (stockCount >= 100) {
  console.log("Stok yeterli!"); // 100 kutu ve üzeri
} else if (stockCount >= 20) {
  console.log("Stok azalıyor!"); // 20-99 kutu arası
} else {
  console.log("Acil sipariş ver!"); // 20 kutu altı
}

// switch-case yapısı
let prescriptionColor = "Kırmızı";

switch (prescriptionColor) {
  case "Kırmızı":
    console.log("Kırmızı reçete: uyuşturucu ilaçlar"); // Kırmızı reçete
    break;
  case "Yeşil":
    console.log("Yeşil reçete: psikotrop ilaçlar"); // Yeşil reçete
    break;
  default:
    console.log("Normal (beyaz) reçete"); // Diğer reçeteler
}
