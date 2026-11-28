# Uy vazifasi — C# kolleksiyalari

[Darsga qaytish](README.md)

1–14-topshiriqlarni mustaqil kichik mashqlar, 15-topshiriqni yakuniy loyiha sifatida
bajaring. Har biriga ishga tushirish yo‘riqnomasi, kutilgan va haqiqiy natijalar,
qisqa izoh qo‘shing. Natijalarni kursdagi
[uy vazifasini topshirish tartibi](../02-github-and-markdown/README.md) bo‘yicha saqlang.
Yechimda LINQ, maxsus klasslar, fayllar yoki ma’lumotlar bazasi shart emas.
Faqat namunaviy ma’lumotlardan foydalaning.

## 1. Ism uchun tekshiruv

`ShowName(string studentName)` metodini yozing.
Chetdagi bo‘shliqlarni tozalang. Natija bo‘sh bo‘lsa, aniq xabar bering;
aks holda ism, uzunlik va birinchi belgini chiqaring.
Asl argumentdagi matn o‘zgarmasligini tushuntiring.

| Argument | Kutilgan natijalar |
| --- | --- |
| `"  Malika  "` | `Ism: Malika`; `Uzunlik: 6`; `Birinchi: M` |
| `"A"` | `Ism: A`; `Uzunlik: 1`; `Birinchi: A` |
| `""` yoki `"   "` | `Ism bo'sh.` |

## 2. Baholar hisobotini chiqaring

`ShowGrades(int[] grades)` metodida `for` orqali baholarni 1 dan raqamlang.
`foreach` orqali jamini hisoblang. Bo‘sh bo‘lmasa, o‘rtachani `double` sifatida hisoblang.
Kasr chiqishi kompyuterning hududiy sozlamalariga bog‘liq ravishda nuqta yoki vergul
bilan ko‘rinishi mumkin; jadvaldagi son qiymatini tekshiring.

| Baholar | Kutilgan mazmun |
| --- | --- |
| `80, 90, 100` | `1-baho: 80`; `2-baho: 90`; `3-baho: 100`; jami 270; o‘rtacha 90 |
| `80, 81` | Jami 161; o‘rtacha 80.5 |
| Bo‘sh massiv | Jami 0; `Baholar hali yo'q.`; bo‘lish bajarilmaydi |

## 3. Ko‘rsatiladigan raqamdan indeksga o‘ting

`ShowSelectedGrade(int[] grades, int gradeNumber)` metodini yozing.
Foydalanuvchiga ko‘rsatiladigan raqam 1 dan boshlanadi; haqiqiy indeks undan
bitta kichik. Noto‘g‘ri raqamni tekshirmasdan indeksga murojaat qilmang.

| Baholar | Raqam | Kutilgan natija |
| --- | --- | --- |
| `80, 90, 100` | 1 | `80` |
| `80, 90, 100` | 3 | `100` |
| `80, 90, 100` | 0, -1 yoki 4, alohida sinovlarda | `Raqam noto'g'ri.` |
| Bo‘sh massiv | 1 | `Raqam noto'g'ri.` |

## 4. Talabalarni qo‘shing va almashtiring

`List<string>` da `"Ali", "Vali"` dan boshlang.
`Add("Malika")`, `AddRange` orqali `"Aziza", "Ali"` qo‘shish
va 1-indeksni `"Valijon"` ga almashtirish amallarini bajaring.

**Kutiladi:** `Elementlar soni: 5`; tartib: `Ali`, `Valijon`, `Malika`, `Aziza`, `Ali`.

`Count` va `Capacity` ni ham chiqaring. Aniq `Capacity` qiymatini taxmin qilish
o‘rniga **`Capacity >= Count`** ekanini tekshiring.
Nima uchun ikkinchi `"Ali"` qolganini tushuntiring.

## 5. Birinchi mos talabani toping

`Find` va alohida shart metodidan foydalanib, `"Ma"` bilan boshlanuvchi birinchi ismni toping.
Natijani ishlatishdan oldin topilmagan holatni hisobga oling.

| Ro‘yxat | Kutilgan natija |
| --- | --- |
| `"Ali", "Malika", "Madina"` | `Malika` |
| `"Ali", "Vali"` | `Talaba topilmadi.` |
| Bo‘sh ro‘yxat | `Talaba topilmadi.` |

**Izohlang:** nega `Madina` emas, `Malika` qaytdi?

## 6. Ro‘yxatdan xavfsiz o‘chiring

`bool` qaytaruvchi `TryRemoveStudent(List<string> students, int studentNumber)`
metodini yozing. 1 dan `Count` gacha bo‘lmagan raqam uchun `false` qaytaring.
Yaroqli raqam uchun `RemoveAt` dan foydalaning va `true` qaytaring.
Chaqiruvchi natija, son va qolgan ismlarni chiqarsin; `false` uchun rad etish xabarini ham ko‘rsatsin.

| Boshlang‘ich ro‘yxat | Raqam | Kutilgan natija |
| --- | --- | --- |
| `"Ali", "Vali", "Malika"` | 2 | `True`; elementlar soni: 2; `Ali`, `Malika` |
| `"Ali", "Vali", "Malika"` | 0 yoki 4, alohida sinovlarda | `False`; `Raqam noto'g'ri.`; elementlar soni: 3; ro‘yxat o‘zgarmaydi |
| `"Ali"` | 1 | `True`; elementlar soni: 0 |
| Bo‘sh ro‘yxat | 1 | `False`; `Raqam noto'g'ri.`; elementlar soni: 0 |

Qo‘shimcha tajriba: `"Ali", "Vali", "Ali"` ustida `Remove("Ali")` bajaring.
Faqat birinchi mos ism o‘chishini kuzating. Bu alohida sinov bo‘lsin.

## 7. Lug‘atni boshqaring

101 → `"Ali"`, 102 → `"Vali"` lug‘atini yarating.
`TryGetValue` orqali qidiring; yo‘q kalitni indeksator bilan o‘qimang.

| Amal | Kutilgan natija |
| --- | --- |
| 101 ni qidirish | `Ali` |
| 999 ni qidirish | `Talaba topilmadi.` |
| Indeksator bilan 101 ni `"Alisher"` ga yangilash | 101 → `Alisher`; elementlar soni: 2 |
| 103 → `"Ali"` ni `Add` bilan qo‘shish | Elementlar soni: 3 |
| 102 ni `Remove` qilish | `True`; elementlar soni: 2 |
| 999 ni `Remove` qilish | `False`; elementlar soni: 2 |

Nega qiymat sifatida `"Ali"` yana saqlanishi mumkin, ammo 101-kalitni
`Add` orqali ikkinchi marta qo‘shish mumkin emasligini yozing.

## 8. Noyob email manzillarini saqlang

Har bir emailni `Trim().ToLowerInvariant()` bilan tayyorlang.
Bo‘sh natijani xabar bilan rad eting; aks holda `HashSet<string>.Add` natijasini chiqaring.
Bu o‘quv tizimi email harflarini farqlamaslikni kelishib olgan; to‘liq email
formatini tekshirish talab qilinmaydi.

| Ketma-ket qiymatlar | Kutilgan natijalar |
| --- | --- |
| `"  ALI@example.com  "`, `"ali@example.com"`, `"vali@example.com"` | `True`; `False`; `True`; elementlar soni: 2 |
| `""`, `"   "` | Har biri uchun `Email bo'sh.`; elementlar soni: 0 |

Yangi nusxada yuqoridagi birinchi sinovni qaytaring.
`Contains("ali@example.com")` — `True`;
uni `Remove` qilish — `True`; qayta `Contains` — `False`.

## 9. Guruh amallari va tur tanlash

A: Ali, Vali, Malika emaillari.
B: Vali, Aziza emaillari.
Har bir amal uchun A to‘plamidan alohida nusxa oling.

| Amal | A’zolar | Elementlar soni |
| --- | --- | --- |
| Birlashma | Ali, Vali, Malika, Aziza emaillari | 4 |
| Kesishma | Vali emaili | 1 |
| A dan B ni ayirish | Ali, Malika emaillari | 2 |

`Contains` va `Count` bilan tasdiqlang, tartibni shart qilmang.
So‘ng quyidagi tanlovlarni bir jumladan asoslang:
ism uchun `string`, uchta nazorat uchun massiv, tartibli ro‘yxat uchun `List`,
ID uchun `Dictionary`, noyob email uchun `HashSet`.
Qaysilarida indeks borligini va qaysi O(1) amallar faqat o‘rtacha holat ekanini ayting.

## 10. Massivdagi eng kichik va eng katta bahoni toping

`int[] grades` massivini sikl bilan aylanib, eng kichik va eng katta bahoni toping.
Tayyor `Min`, `Max` yoki saralash metodlaridan foydalanmang.
Massivni o‘zgartirmang.

Avval massiv bo‘shligini tekshiring. Bo‘sh bo‘lmasa, eng kichik va eng katta
qiymatning boshlang‘ich qiymati sifatida birinchi elementni oling.
Qolgan elementlarni shu qiymatlar bilan taqqoslab boring.

| Baholar | Kutilgan natijalar |
| --- | --- |
| `80, 95, 70, 100, 85` | `Eng kichik: 70`; `Eng katta: 100` |
| `90` | `Eng kichik: 90`; `Eng katta: 90` |
| `75, 75, 75` | `Eng kichik: 75`; `Eng katta: 75` |
| Bo‘sh massiv | `Baholar hali yo'q.` |

**Izohlang:** eng kichik bahoni boshida `0` deb olish nega noto‘g‘ri natija berishi mumkin?

## 11. Massivda o‘tish baliga yetganlarni sanang

`int[] grades` da har bir talabaning bitta yakuniy bahosi saqlangan.
Baholar 0 dan 100 gacha bo‘lsin. **60 va undan yuqori** baho olganlar sonini
sikl va shart yordamida hisoblang; qolganlar sonini ham chiqaring.
Boshlang‘ich massivni o‘zgartirmang.

| Baholar | Kutilgan natijalar |
| --- | --- |
| `45, 60, 90, 59, 100` | `O'tganlar: 3`; `O'tmaganlar: 2` |
| `60` | `O'tganlar: 1`; `O'tmaganlar: 0` |
| `0, 20, 59` | `O'tganlar: 0`; `O'tmaganlar: 3` |
| Bo‘sh massiv | `O'tganlar: 0`; `O'tmaganlar: 0` |

**Izohlang:** shartda `> 60` emas, `>= 60` yozilishi nima uchun muhim?

## 12. List ichidan kerakli baholarni ajrating

`List<int> grades` ro‘yxatidan **80 va undan yuqori** baholarni yangi
`List<int> selectedGrades` ro‘yxatiga qo‘shing.
`foreach`, `if` va `Add` ishlating; tayyor filtrlash metodlari kerak emas.
Asl ro‘yxat o‘zgarmasin, yangi ro‘yxatda tartib va takroriy baholar saqlansin.

| Asl ro‘yxat | Yangi ro‘yxat | Yangi elementlar soni |
| --- | --- | --- |
| `75, 90, 80, 60, 90` | `90, 80, 90` | 3 |
| `80` | `80` | 1 |
| `40, 55` | Bo‘sh; `Mos baholar yo'q.` | 0 |
| Bo‘sh ro‘yxat | Bo‘sh; `Mos baholar yo'q.` | 0 |

Har bir sinovdan keyin asl ro‘yxatni ham chiqaring va o‘zgarmaganini tekshiring.
**Izohlang:** nega bu vazifada `HashSet<int>` emas, `List<int>` kerak?

## 13. Dictionary bilan ismlar necha marta kelganini hisoblang

Guruhdagi bir nechta talabaning ismi bir xil bo‘lishi mumkin.
`string[] students` dagi har bir ism necha marta uchrashini
`Dictionary<string, int> nameCounts` yordamida hisoblang.
Bu lug‘at talabaning shaxsini emas, **ismning takrorlanish sonini** saqlaydi.

Har bir ism uchun `TryGetValue` bilan mavjud sonni oling.
Ism bor bo‘lsa, indeksator orqali sonni bittaga oshiring; yo‘q bo‘lsa,
`Add` orqali boshlang‘ich `1` qiymatini kiriting.
Bu mashqda ismlar oldindan tozalangan, katta-kichik harflar esa farqlanadi.

| Ismlar massivi | Kutilgan juftliklar | Lug‘atdagi elementlar soni |
| --- | --- | --- |
| `"Ali", "Vali", "Ali", "Malika", "Vali", "Ali"` | Ali → 3; Vali → 2; Malika → 1 | 3 |
| `"Ali"` | Ali → 1 | 1 |
| `"Ali", "ali"` | Ali → 1; ali → 1 | 2 |
| Bo‘sh massiv | `Ismlar yo'q.` | 0 |

Natijani chiqarishda `nameCounts.Keys` orqali kalitlarni `foreach` bilan
aylanishingiz mumkin; har bir kalitning qiymatini indeksator bilan o‘qing.
Chiqarish tartibi shart emas.
**Izohlang:** lug‘atning `Count` qiymati jami talabalar sonini bildiradimi?

## 14. Dictionary dagi o‘quv daqiqalarini yangilang

`Dictionary<int, int> minutesById` da ID bo‘yicha talabaning o‘quv daqiqalari saqlansin:
101 → 20, 102 → 30.
`int[] completedSessionIds` dagi har bir ID uchun mavjud daqiqalarga **10** qo‘shing.
Bir ID bir necha marta kelsa, har bir mashg‘ulot alohida hisoblanadi.

`TryGetValue` bilan tekshiring. ID topilsa, yangi jami qiymatni indeksator orqali
yozing; topilmasa, `ID topilmadi: ...` xabarini chiqaring va yangi kalit qo‘shmang.
Har bir jadval qatori uchun boshlang‘ich lug‘atni qaytadan yarating.

| Mashg‘ulot ID lari | Kutilgan xabar | Yakuniy qiymatlar |
| --- | --- | --- |
| `101, 102, 101, 999` | `ID topilmadi: 999` | 101 → 40; 102 → 40 |
| `102, 102` | Topilmagan ID yo‘q | 101 → 20; 102 → 50 |
| `999` | `ID topilmadi: 999` | 101 → 20; 102 → 30 |
| Bo‘sh massiv | Topilmagan ID yo‘q | 101 → 20; 102 → 30 |

Barcha holatlarda lug‘atning `Count` qiymati `2` bo‘lib qolsin.
Yakuniy qiymatlarni avval 101, keyin 102 uchun chiqaring.
**Izohlang:** nima uchun mavjud ID ni yangilashda `Add` ishlatilmadi?

## 15. Yakuniy loyiha — kichik guruh

[Darsning 27-slaydidagi](README.md#27-slayd-yakuniy-amaliy-topshiriq) loyihani bajaring.
Takrorlanadigan ro‘yxatdan o‘tkazish tekshiruvlarini `bool` qaytaradigan metodga ajrating.
U ID, ism, email va uchta kolleksiyani parametr sifatida olsin.
Har bir rad etish sababi konsolda aniq ko‘rinsin; `false` ni izohsiz yutib yubormang.
Asosiy dastur kolleksiyalarni bir marta yaratib, barcha urinishlarda shu nusxalarni uzatsin.

| Ketma-ket urinish | Kutilgan qaror | Uchala kolleksiyadagi elementlar soni |
| --- | --- | --- |
| 101, `"  Ali  "`, `"ali@example.com"` | Qabul | 1 |
| 102, `"Vali"`, `"vali@example.com"` | Qabul | 2 |
| 103, `"Malika"`, `"malika@example.com"` | Qabul | 3 |
| 101, `"Aziza"`, `"aziza@example.com"` | ID band, rad | 3 |
| 104, `"Sarvar"`, `" ALI@example.com "` | Email band, rad | 3 |
| 105, `"   "`, `"madina@example.com"` | Ism bo‘sh, rad | 3 |
| 106, `"Madina"`, `"   "` | Email bo‘sh, rad | 3 |

Ism va emailni tozalang; emailni kelishilganidek kichik harfga o‘tkazing.
Tekshiruv tartibi: bo‘sh ism → bo‘sh email → band ID → band email → qo‘shish.
Qabul qilinmaguncha hech bir kolleksiyaga yozmang.

**Topshirish mezonlari:**

1. `List<string>` da `Ali`, `Vali`, `Malika` shu tartibda qolsin.
2. `Dictionary<int, string>` da 102 → `Vali`; 999 uchun topilmadi xabari chiqsin.
3. `HashSet<string>` da uchta noyob email bo‘lsin; tartib talab qilinmasin.
4. Ali uchun `{ 80, 90, 100 }` massivi o‘rtachasi `90` bo‘lsin.
5. Alohida bo‘sh baholar sinovida bo‘lish bajarilmasin.
6. Har bir rad etishdan keyin barcha kolleksiyalarning soni va tarkibi o‘zgarmasin.
7. Qisqa izohda har bir turning nima uchun tanlanganini ayting.

**O‘zini baholash:** kod ishlaydimi, noto‘g‘ri urinishlarni tushunarli rad etadimi,
hamda tanlovlaringizni kodga qaramasdan tushuntira olasizmi?