// Aritmetik Operatörler
let boxPrice = 120; // İlaç kutu fiyatı (TL)
let discount = 20; // SGK katkı indirimi (TL)
let totalPrice = boxPrice + discount; // Toplama
let netPrice = boxPrice - discount; // Çıkarma
let stockValue = boxPrice * 50; // Çarpma
let pricePerPill = boxPrice / 20; // Bölme
let leftoverPills = 30 % 7; // Kalan

// Karşılaştırma Operatörleri
console.log(boxPrice > discount); // Kutu fiyatı, indirimden büyük mü?
console.log(boxPrice === 120); // Kutu fiyatı tam olarak 120 TL mi?
console.log(boxPrice !== discount); // Kutu fiyatı, indirime eşit değil mi?

// Mantıksal Operatörler
let hasPrescription = true;
let isInStock = false;
console.log(hasPrescription && isInStock); // VE operatörü
console.log(hasPrescription || isInStock); // VEYA operatörü
console.log(!hasPrescription); // DEĞİL operatörü
