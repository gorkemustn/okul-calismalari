// for döngüsü
for (let shelf = 1; shelf <= 5; shelf++) {
  console.log("Raf numarası: " + shelf); // 1'den 5'e kadar yazdırır
}

// while döngüsü
let order = 0;
while (order < 5) {
  console.log("Sipariş no: " + order); // order 5'ten küçük olduğu sürece
  order++;
}

// do-while döngüsü
let dose = 0;
do {
  console.log("Günlük doz: " + dose); // En az bir kez çalışır
  dose++;
} while (dose < 5);
