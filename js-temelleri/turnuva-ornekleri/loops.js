// for döngüsü
for (let week = 1; week <= 5; week++) {
  console.log("Hafta: " + week); // 1'den 5'e kadar yazdırır
}

// while döngüsü
let match = 0;
while (match < 5) {
  console.log("Maç no: " + match); // match 5'ten küçük olduğu sürece
  match++;
}

// do-while döngüsü
let penalty = 0;
do {
  console.log("Penaltı atışı: " + penalty); // En az bir kez çalışır
  penalty++;
} while (penalty < 5);
