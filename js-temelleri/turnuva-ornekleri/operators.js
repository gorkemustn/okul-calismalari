// Aritmetik Operatörler
let homeGoals = 3; // Ev sahibi takımın golleri
let awayGoals = 1; // Deplasman takımının golleri
let totalGoals = homeGoals + awayGoals; // Toplama
let goalDifference = homeGoals - awayGoals; // Çıkarma
let winPoints = 3 * 4; // Çarpma (4 galibiyet x 3 puan)
let goalsPerMatch = 12 / 4; // Bölme
let byeTeams = 9 % 2; // Kalan (eşleşemeyen takım sayısı)

// Karşılaştırma Operatörleri
console.log(homeGoals > awayGoals); // Ev sahibi, deplasmandan fazla gol attı mı?
console.log(homeGoals === 3); // Ev sahibi tam olarak 3 gol mü attı?
console.log(homeGoals !== awayGoals); // Maç berabere bitmedi mi?

// Mantıksal Operatörler
let isQualified = true;
let hasRedCard = false;
console.log(isQualified && hasRedCard); // VE operatörü
console.log(isQualified || hasRedCard); // VEYA operatörü
console.log(!isQualified); // DEĞİL operatörü
