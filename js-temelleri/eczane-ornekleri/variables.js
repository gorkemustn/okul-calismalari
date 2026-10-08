// Değişken Tanımlama: const, let

// 'const' ile tanımlanan değişkenlerin değeri sonradan değiştirilemez.
// Genellikle değeri değişmeyecek veriler için tercih edilir.
const medicineName = "Parol";
const dosageMg = 500;
const isPrescriptionRequired = false;

// 'let' ile tanımlanan değişkenlerin değeri sonradan değiştirilebilir.
let output = "";
let stockStatus = "Stokta Var";
stockStatus = "Stok Azaldı"; // Değerini güncelleyebiliriz.

// Diğer Temel Veri Tipleri
const prescriptionNo = null; // Değişkenin bilinçli olarak boş bırakıldığını belirtir.
let expiryDate; // Değer atanmamış bir değişken varsayılan olarak 'undefined' olur.

// Daha Karmaşık Veri Yapıları
const categories = ["Ağrı Kesici", "Antibiyotik", "Vitamin", "Şurup"]; // İlaç kategorilerinin listesi (dizi).
const medicine = {
  mname: "Parol",
  mprice: 45.5,
  misPrescriptionRequired: false,
  manufacturer: { // İç içe nesne (Nested Object)
    company: "Atabay",
    country: "Turkey",
  },
  activeIngredients: ["Parasetamol"], // Nesne içinde bir dizi
};

// Modern Yöntem: Template Literals (``) ile string oluşturma
// Bu yöntem, '+' ile string birleştirmekten daha okunaklı ve kullanışlıdır.
output = `Medicine: ${medicineName}\nDosage: ${dosageMg} mg\nPrescription Required: ${isPrescriptionRequired}\nStock Status: ${stockStatus}\nPrescription No: ${prescriptionNo}\nExpiry Date: ${expiryDate}\nCategories: ${categories.join(", ")}\nMedicine Info: ${JSON.stringify(medicine, null, 2)}`;

// Sonucu HTML elementine yazdır. Bu satırın çalışması için HTML'de 'variablesOutput' id'li bir element olmalıdır.
const outputElement = document.getElementById("variablesOutput");
if (outputElement) {
  outputElement.textContent = output;
}
