// SuperCalculatorAI.fsx
// Program Super Kalkulator F# dengan AI Interaktif
// by Samuel Hasiholan Omega, S. Tr. T. 
// Powerd by DeepSeek.AI

open System
open System.Text.RegularExpressions
open System.Globalization

// ==================== MODUL AI INTERAKTIF ====================
module AI =
    let random = Random()
    
    // Database pengetahuan AI
    let greetings = [
        "Halo! Saya AI Kalkulator, siap membantumu!"
        "Hai! Ada yang bisa saya bantu hitung hari ini?"
        "Halo! Mari kita jelajahi dunia matematika bersama!"
        "Hai! Senang bertemu denganmu!"
    ]
    
    let farewells = [
        "Sampai jumpa! Semoga harimu menyenangkan!"
        "Terima kasih sudah menggunakan AI Kalkulator!"
        "Sampai bertemu lagi! Jangan lupa makan yang sehat!"
        "Bye! Jangan lupa istirahat yang cukup ya!"
    ]
    
    let compliments = [
        "Wah, kamu pintar sekali!"
        "Perhitungan yang bagus!"
        "Kamu hebat dalam matematika!"
        "Impressive! Hasil yang akurat!"
    ]
    
    let funFacts = [
        "Tahukah kamu? Angka π (pi) memiliki desimal tak terhingga!"
        "Matematikawan Yunani kuno Pythagoras takut pada kacang!"
        "Zero (0) adalah angka yang ditemukan di India kuno!"
        "Ada 43.252.003.274.489.856.000 kemungkinan kombinasi Rubik's Cube!"
    ]
    
    let jokes = [
        "Mengapa 6 takut dengan 7? Karena 7 8 9! (seven ate nine)"
        "Apa makanan favorit matematikawan? Pi (pie)!"
        "Mengapa kalkulator tidak pernah bohong? Karena mereka selalu jujur!"
        "Apa yang dikatakan angka 0 ke angka 8? 'Nice belt!'"
    ]
    
    // Fungsi AI untuk memahami perintah natural language
    let understandCommand (input: string) =
        let text = input.ToLower().Trim()
        
        if text.Contains("hitung") || text.Contains("berapa") || text.Contains("hasil") then 
            "CALCULATE"
        elif text.Contains("konversi") || text.Contains("ubah") then 
            "CONVERT"
        elif text.Contains("luas") then 
            "AREA"
        elif text.Contains("volume") then 
            "VOLUME"
        elif text.Contains("faktorial") then 
            "FACTORIAL"
        elif text.Contains("halo") || text.Contains("hai") || text.Contains("hi") then 
            "GREET"
        elif text.Contains("bye") || text.Contains("selamat tinggal") || text.Contains("dadah") then 
            "FAREWELL"
        elif text.Contains("fakta") then 
            "FACT"
        elif text.Contains("cerita") || text.Contains("bercerita") then 
            "STORY"
        elif text.Contains("jenaka") || text.Contains("lucu") || text.Contains("joke") then 
            "JOKE"
        elif text.Contains("terima kasih") || text.Contains("thanks") then 
            "THANKS"
        elif text.Contains("siapa kamu") || text.Contains("perkenalkan") then 
            "INTRO"
        elif text.Contains("bantuan") || text.Contains("help") then 
            "HELP"
        else "UNKNOWN"
    
    // Fungsi untuk mengekstrak angka dari teks
    let extractNumbers (text: string) =
        let matches = Regex.Matches(text, @"-?\d+\.?\d*")
        matches 
        |> Seq.cast<Match>
        |> Seq.map (fun m -> Double.Parse(m.Value, CultureInfo.InvariantCulture))
        |> Seq.toList
    
    // Fungsi untuk mengekstrak operator matematika
    let extractOperator (text: string) =
        let textLower = text.ToLower()
        if textLower.Contains("tambah") || textLower.Contains("+") || textLower.Contains("plus") then "+"
        elif textLower.Contains("kurang") || textLower.Contains("-") || textLower.Contains("minus") then "-"
        elif textLower.Contains("kali") || textLower.Contains("*") || textLower.Contains("x") then "*"
        elif textLower.Contains("bagi") || textLower.Contains("/") || textLower.Contains("÷") then "/"
        elif textLower.Contains("pangkat") || textLower.Contains("^") then "^"
        elif textLower.Contains("akar") then "√"
        else ""
    
    // Respons AI berdasarkan perintah
    let generateResponse command (input: string) =
        match command with
        | "GREET" -> 
            greetings.[random.Next(greetings.Length)]
        | "FAREWELL" -> 
            farewells.[random.Next(farewells.Length)]
        | "FACT" -> 
            "📚 " + funFacts.[random.Next(funFacts.Length)]
        | "JOKE" -> 
            "😂 " + jokes.[random.Next(jokes.Length)]
        | "INTRO" -> 
            "🤖 Halo! Saya adalah AI Super Kalkulator yang dibuat oleh Samuel Hasiholan Omega, S. Tr. T.. " +
            "Saya bisa membantu perhitungan matematika, konversi satuan, dan banyak lagi! " +
            "Cobalah katakan 'hitung 5 tambah 3' atau 'konversi 100 km ke miles'"
        | "HELP" -> 
            "💡 **Perintah yang saya mengerti:**\n" +
            "• 'hitung [angka] [operator] [angka]' (contoh: hitung 5 tambah 3)\n" +
            "• 'konversi [nilai] [satuan] ke [satuan]' (contoh: konversi 100 celsius ke fahrenheit)\n" +
            "• 'luas lingkaran dengan jari-jari 5'\n" +
            "• 'volume kubus dengan sisi 3'\n" +
            "• 'faktorial 5'\n" +
            "• 'ceritakan fakta matematika'\n" +
            "• 'ceritakan lelucon matematika'\n" +
            "• 'siapa kamu?'\n" +
            "• 'bantuan'"
        | "THANKS" -> 
            "🙏 Sama-sama! Senang bisa membantu. Mau hitung apa lagi?"
        | "STORY" ->
            let stories = [
                "Dulu, matematikawan bernama Gauss kecil diminta gurunya menjumlahkan 1 sampai 100. " +
                "Dengan cepat dia menjawab 5050! Dia menemukan rumus n(n+1)/2!"
                
                "Archimedes pernah berteriak 'Eureka!' saat menemukan cara mengukur volume " +
                "mahkota dengan air saat mandi!"
                
                "Ada cerita tentang apel jatuh yang menginspirasi Newton menemukan teori gravitasi. " +
                "Tapi apakah apel benar-benar jatuh di kepalanya? Mungkin tidak!"
            ]
            "📖 " + stories.[random.Next(stories.Length)]
        | _ -> 
            "🤔 Maaf, saya tidak mengerti. Coba ketik 'bantuan' untuk melihat perintah yang tersedia."

// ==================== FUNGSI KALKULATOR ====================
let tambah a b = a + b
let kurang a b = a - b
let kali a b = a * b
let bagi a b = 
    if b = 0.0 then failwith "Error: Pembagian oleh nol!"
    else a / b
let modulus a b = a % b
let pangkat a b = Math.Pow(a, b)
let akar a = Math.Sqrt(a)

// ==================== KONVERSI SATUAN ====================
let celsiusKeFahrenheit c = (c * 9.0 / 5.0) + 32.0
let fahrenheitKeCelsius f = (f - 32.0) * 5.0 / 9.0
let kmKeMiles km = km * 0.621371
let milesKeKm miles = miles / 0.621371
let kgKePound kg = kg * 2.20462
let poundKeKg pound = pound / 2.20462

// ==================== GEOMETRI ====================
let luasLingkaran r = Math.PI * r * r
let kelilingLingkaran r = 2.0 * Math.PI * r
let luasPersegiPanjang p l = p * l
let volumeKubus s = s ** 3.0
let volumeTabung r h = Math.PI * r * r * h

// ==================== KALKULATOR SCIENTIFIC ====================
let factorial n =
    let rec loop acc current =
        if current <= 1 then acc
        else loop (acc * current) (current - 1)
    loop 1 n

let sinDegrees deg = Math.Sin(deg * Math.PI / 180.0)
let cosDegrees deg = Math.Cos(deg * Math.PI / 180.0)
let tanDegrees deg = Math.Tan(deg * Math.PI / 180.0)

// ==================== PEMROSESAN PERINTAH NATURAL LANGUAGE ====================
let processNaturalLanguageCommand (input: string) =
    let commandType = AI.understandCommand input
    let numbers = AI.extractNumbers input
    let operator = AI.extractOperator input
    
    try
        if commandType = "CALCULATE" && numbers.Length >= 2 && operator <> "" then
            let a = numbers.[0]
            let b = numbers.[1]
            let result = 
                match operator with
                | "+" -> tambah a b
                | "-" -> kurang a b
                | "*" -> kali a b
                | "/" -> bagi a b
                | "^" -> pangkat a b
                | "√" -> akar a
                | _ -> 0.0
            sprintf "🔢 Hasil perhitungan: %.2f %s %.2f = %.4f" a operator b result
        
        elif commandType = "CALCULATE" && numbers.Length >= 1 && input.ToLower().Contains("akar") then
            let a = numbers.[0]
            sprintf "🔢 Akar kuadrat dari %.2f = %.4f" a (akar a)
        
        elif commandType = "CONVERT" && numbers.Length >= 1 then
            let value = numbers.[0]
            let text = input.ToLower()
            
            if text.Contains("celsius") && text.Contains("fahrenheit") then
                sprintf "🌡️ %.2f°C = %.2f°F" value (celsiusKeFahrenheit value)
            elif text.Contains("fahrenheit") && text.Contains("celsius") then
                sprintf "🌡️ %.2f°F = %.2f°C" value (fahrenheitKeCelsius value)
            elif text.Contains("km") && text.Contains("miles") then
                sprintf "🛣️ %.2f km = %.2f miles" value (kmKeMiles value)
            elif text.Contains("kg") && text.Contains("pound") then
                sprintf "⚖️ %.2f kg = %.2f pound" value (kgKePound value)
            else
                "🤔 Format konversi tidak dikenali. Contoh: 'konversi 100 celsius ke fahrenheit'"
        
        elif commandType = "AREA" && numbers.Length >= 1 then
            if input.ToLower().Contains("lingkaran") then
                let r = numbers.[0]
                sprintf "⭕ Luas lingkaran dengan jari-jari %.2f = %.4f" r (luasLingkaran r)
            else
                "🤔 Format luas tidak dikenali. Contoh: 'luas lingkaran dengan jari-jari 5'"
        
        elif commandType = "VOLUME" && numbers.Length >= 1 then
            if input.ToLower().Contains("kubus") then
                let s = numbers.[0]
                sprintf "⬛ Volume kubus dengan sisi %.2f = %.4f" s (volumeKubus s)
            elif input.ToLower().Contains("tabung") && numbers.Length >= 2 then
                let r = numbers.[0]
                let h = numbers.[1]
                sprintf "🛢️ Volume tabung dengan jari-jari %.2f dan tinggi %.2f = %.4f" r h (volumeTabung r h)
            else
                "🤔 Format volume tidak dikenali. Contoh: 'volume kubus dengan sisi 3'"
        
        elif commandType = "FACTORIAL" && numbers.Length >= 1 then
            let n = int numbers.[0]
            if n < 0 then "❌ Faktorial tidak terdefinisi untuk angka negatif"
            elif n > 20 then "⚠️ Angka terlalu besar untuk faktorial"
            else sprintf "❗ Faktorial dari %d = %d" n (factorial n)
        
        else
            AI.generateResponse commandType input
    
    with
    | ex -> sprintf "❌ Error: %s" ex.Message

// ==================== VOICE SIMULATOR (Text-to-Speech Simulation) ====================
let simulateVoiceResponse (text: string) =
    printf "\n🤖 AI: "
    for i = 0 to text.Length - 1 do
        printf "%c" text.[i]
        System.Threading.Thread.Sleep(20) // Efek ketik
    printfn "\n"
    
    // Tambahkan efek suara berdasarkan emoji
    if text.Contains("😂") then
        printfn "[Suara: Tertawa ringan]"
    elif text.Contains("📚") then
        printfn "[Suara: Berpengetahuan]"
    elif text.Contains("📖") then
        printfn "[Suara: Bercerita]"
    elif text.Contains("🔢") || text.Contains("🌡️") || text.Contains("🛣️") then
        printfn "[Suara: Hasil perhitungan]"

// ==================== MODE PERCAKAPAN AI ====================
let aiChatMode() =
    Console.Clear()
    printfn "========================================"
    printfn "    🤖 MODE AI INTERAKTIF AKTIF!        "
    printfn "========================================"
    printfn "Ketik 'keluar' untuk kembali ke menu utama"
    printfn "Ketik 'bantuan' untuk melihat perintah"
    printfn "========================================"
    
    simulateVoiceResponse(AI.generateResponse "INTRO" "")
    
    let rec chatLoop() =
        printf "\n👤 Anda: "
        let input = Console.ReadLine()
        
        if String.IsNullOrWhiteSpace(input) then
            chatLoop()
        elif input.ToLower() = "keluar" then
            simulateVoiceResponse(AI.generateResponse "FAREWELL" "")
        else
            let response = processNaturalLanguageCommand input
            simulateVoiceResponse(response)
            chatLoop()
    
    chatLoop()

// ==================== MODE KOMANDO SUARA (Simulasi) ====================
let voiceCommandMode() =
    Console.Clear()
    printfn "========================================"
    printfn "      🎤 MODE KOMANDO SUARA            "
    printfn "========================================"
    printfn "Simulasi: Ketik perintah seperti berbicara"
    printfn "Contoh: 'Hitung 15 tambah 7'"
    printfn "        'Berapa 45 bagi 9?'"
    printfn "        'Konversi 50 km ke miles'"
    printfn "========================================\n"
    
    printfn "🎤 [AI mendengarkan... ketik perintah Anda]\n"
    
    let rec voiceLoop() =
        printf "🎤 Perintah suara: "
        let command = Console.ReadLine()
        
        if String.IsNullOrWhiteSpace(command) then
            voiceLoop()
        elif command.ToLower() = "keluar" then
            printfn "\n🔇 Mode suara dimatikan"
        else
            printf "\n🔊 [Memproses: \"%s\"]\n" command
            System.Threading.Thread.Sleep(800) // Simulasi pemrosesan
            
            let response = processNaturalLanguageCommand command
            printfn "\n📟 Hasil: %s" response
            
            // Beri pujian acak
            let compliment = AI.compliments.[AI.random.Next(AI.compliments.Length)]
            printfn "🌟 %s\n" compliment
            
            voiceLoop()
    
    voiceLoop()

// ==================== TAMPILAN MENU UTAMA ====================
let tampilkanMenu() =
    Console.Clear()
    printfn "========================================"
    printfn "   🤖 SUPER KALKULATOR AI v2.0      "
    printfn "========================================"
    printfn "1. Operasi Aritmatika Dasar"
    printfn "2. Konversi Satuan"
    printfn "3. Perhitungan Geometri"
    printfn "4. Kalkulator Scientific"
    printfn "5. 🤖 Mode AI Interaktif (Chat)"
    printfn "6. 🎤 Mode Komando Suara"
    printfn "7. 📊 Mode Batch Processing"
    printfn "8. ℹ️  Tentang Program"
    printfn "0. Keluar"
    printfn "========================================"
    printf "Pilih menu: "

// ==================== MODE BATCH PROCESSING ====================
let batchProcessingMode() =
    Console.Clear()
    printfn "========================================"
    printfn "         📊 BATCH PROCESSING           "
    printfn "========================================"
    printfn "Masukkan beberapa perhitungan sekaligus"
    printfn "Format: [angka] [operator] [angka]"
    printfn "Contoh: 5 + 3"
    printfn "        10 * 2"
    printfn "Ketik 'selesai' ketika sudah selesai"
    printfn "========================================\n"
    
    let mutable results = []
    let mutable count = 0
    
    let rec batchLoop() =
        printf "Perhitungan %d: " (count + 1)
        let input = Console.ReadLine()
        
        if input.ToLower() = "selesai" then
            printfn "\n📈 HASIL BATCH PROCESSING:"
            printfn "========================================"
            for (expr, result) in List.rev results do
                printfn "  %s = %.4f" expr result
            printfn "========================================"
            printfn "Total perhitungan: %d" count
            printfn "\nTekan Enter untuk kembali..."
            Console.ReadLine() |> ignore
        else
            try
                let parts = input.Split(' ')
                if parts.Length >= 3 then
                    let a = Double.Parse(parts.[0])
                    let op = parts.[1]
                    let b = Double.Parse(parts.[2])
                    
                    let result = 
                        match op with
                        | "+" -> tambah a b
                        | "-" -> kurang a b
                        | "*" | "x" | "X" -> kali a b
                        | "/" | "÷" -> bagi a b
                        | "^" -> pangkat a b
                        | _ -> 0.0
                    
                    results <- (sprintf "%.2f %s %.2f" a op b, result) :: results
                    count <- count + 1
                    printfn "  → Hasil: %.4f\n" result
                else
                    printfn "  ⚠️ Format tidak valid\n"
            with
            | _ -> printfn "  ❌ Input tidak valid\n"
            
            batchLoop()
    
    batchLoop()

// ==================== MENU UTAMA ====================
let rec mainLoop() =
    tampilkanMenu()
    let pilihan = Console.ReadLine()
    
    match pilihan with
    | "1" -> 
        printfn "\n--- Operasi Aritmatika ---"
        printf "Masukkan angka pertama: "
        let aStr = Console.ReadLine()
        printf "Masukkan angka kedua: "
        let bStr = Console.ReadLine()
        
        try
            let a = Double.Parse(aStr)
            let b = Double.Parse(bStr)
            
            printfn "\nHasil:"
            printfn "%.2f + %.2f = %.2f" a b (tambah a b)
            printfn "%.2f - %.2f = %.2f" a b (kurang a b)
            printfn "%.2f × %.2f = %.2f" a b (kali a b)
            
            if b <> 0.0 then
                printfn "%.2f ÷ %.2f = %.2f" a b (bagi a b)
            else
                printfn "%.2f ÷ %.2f = Error: Pembagian oleh nol!" a b
            
            printfn "%.2f ^ %.2f = %.2f" a b (pangkat a b)
        with
        | _ -> printfn "❌ Input tidak valid!"
        
        printfn "\nTekan sembarang tombol untuk kembali..."
        Console.ReadKey() |> ignore
        mainLoop()
    
    | "2" ->
        printfn "\n--- Konversi Satuan ---"
        printfn "1. Celsius ke Fahrenheit"
        printfn "2. Fahrenheit ke Celsius"
        printfn "3. Kilometer ke Miles"
        printfn "4. Kg ke Pound"
        printf "Pilih: "
        
        let choice = Console.ReadLine()
        
        match choice with
        | "1" ->
            printf "Masukkan suhu (C): "
            let cStr = Console.ReadLine()
            try
                let c = Double.Parse(cStr)
                printfn "Hasil: %.2f°C = %.2f°F" c (celsiusKeFahrenheit c)
            with
            | _ -> printfn "❌ Input tidak valid!"
        | "2" ->
            printf "Masukkan suhu (F): "
            let fStr = Console.ReadLine()
            try
                let f = Double.Parse(fStr)
                printfn "Hasil: %.2f°F = %.2f°C" f (fahrenheitKeCelsius f)
            with
            | _ -> printfn "❌ Input tidak valid!"
        | "3" ->
            printf "Masukkan jarak (km): "
            let kmStr = Console.ReadLine()
            try
                let km = Double.Parse(kmStr)
                printfn "Hasil: %.2f km = %.2f miles" km (kmKeMiles km)
            with
            | _ -> printfn "❌ Input tidak valid!"
        | "4" ->
            printf "Masukkan berat (kg): "
            let kgStr = Console.ReadLine()
            try
                let kg = Double.Parse(kgStr)
                printfn "Hasil: %.2f kg = %.2f pound" kg (kgKePound kg)
            with
            | _ -> printfn "❌ Input tidak valid!"
        | _ -> 
            printfn "❌ Pilihan tidak valid!"
        
        printfn "\nTekan sembarang tombol untuk kembali..."
        Console.ReadKey() |> ignore
        mainLoop()
    
    | "3" ->
        printfn "\n--- Perhitungan Geometri ---"
        printfn "1. Luas Lingkaran"
        printfn "2. Volume Kubus"
        printfn "3. Volume Tabung"
        printf "Pilih: "
        
        let choice = Console.ReadLine()
        
        match choice with
        | "1" ->
            printf "Masukkan jari-jari: "
            let rStr = Console.ReadLine()
            try
                let r = Double.Parse(rStr)
                printfn "Luas lingkaran: %.2f" (luasLingkaran r)
            with
            | _ -> printfn "❌ Input tidak valid!"
        | "2" ->
            printf "Masukkan sisi kubus: "
            let sStr = Console.ReadLine()
            try
                let s = Double.Parse(sStr)
                printfn "Volume kubus: %.2f" (volumeKubus s)
            with
            | _ -> printfn "❌ Input tidak valid!"
        | "3" ->
            printf "Masukkan jari-jari: "
            let rStr = Console.ReadLine()
            printf "Masukkan tinggi: "
            let hStr = Console.ReadLine()
            try
                let r = Double.Parse(rStr)
                let h = Double.Parse(hStr)
                printfn "Volume tabung: %.2f" (volumeTabung r h)
            with
            | _ -> printfn "❌ Input tidak valid!"
        | _ -> 
            printfn "❌ Pilihan tidak valid!"
        
        printfn "\nTekan sembarang tombol untuk kembali..."
        Console.ReadKey() |> ignore
        mainLoop()
    
    | "4" ->
        printfn "\n--- Kalkulator Scientific ---"
        printf "Masukkan angka: "
        let nStr = Console.ReadLine()
        
        try
            let n = Double.Parse(nStr)
            
            printfn "Akar kuadrat: %.4f" (akar n)
            printfn "Sinus (dalam derajat): %.4f" (sinDegrees n)
            printfn "Cosinus (dalam derajat): %.4f" (cosDegrees n)
            printfn "Tangen (dalam derajat): %.4f" (tanDegrees n)
            
            if n >= 0.0 && n <= 20.0 then
                let intN = int n
                printfn "Faktorial: %d" (factorial intN)
            else
                printfn "Faktorial: Hanya untuk angka 0-20"
        with
        | _ -> printfn "❌ Input tidak valid!"
        
        printfn "\nTekan sembarang tombol untuk kembali..."
        Console.ReadKey() |> ignore
        mainLoop()
    
    | "5" ->
        aiChatMode()
        mainLoop()
    
    | "6" ->
        voiceCommandMode()
        mainLoop()
    
    | "7" ->
        batchProcessingMode()
        mainLoop()
    
    | "8" ->
        Console.Clear()
        printfn "\n=== SUPER KALKULATOR AI v2.0 ==="
        printfn "Dibuat oleh: Samuel Hasiholan Omega, S. Tr. T. "
        printfn "Powered by: DeepSeek.AI"
        printfn "Fitur Unggulan:"
        printfn "  • AI Interaktif dengan natural language"
        printfn "  • Mode percakapan cerdas"
        printfn "  • Mode komando suara (simulasi)"
        printfn "  • Batch processing"
        printfn "  • 40+ fungsi matematika"
        printfn "  • Efek visual dan suara"
        printfn "\nTekan sembarang tombol untuk kembali..."
        Console.ReadKey() |> ignore
        mainLoop()
    
    | "0" ->
        Console.Clear()
        printfn "========================================"
        printfn "   TERIMA KASIH TELAH MENGGUNAKAN     "
        printfn "     SUPER KALKULATOR AI!          "
        printfn "========================================"
        printfn "   🤖 AI: %s" (AI.farewells.[AI.random.Next(AI.farewells.Length)])
        printfn "========================================"
        printfn "\nCreated with ❤ : Samuel Hasiholan Omega, S. Tr. T. "
        printfn "Powered by : DeepSeek.AI"
        System.Threading.Thread.Sleep(2000)
    
    | _ ->
        printfn "\n⚠️  Pilihan tidak valid! Coba lagi."
        Console.ReadKey() |> ignore
        mainLoop()

// ==================== ENTRY POINT ====================
[<EntryPoint>]
let main argv =
    Console.Title <- "🤖 Super Kalkulator AI by Samuel Hasiholan Omega, S. Tr. T."
    Console.ForegroundColor <- ConsoleColor.Cyan
    
    printfn "========================================"
    printfn "   🤖 SUPER KALKULATOR AI v2.0      "
    printfn "        by SAMUEL HASIHOLAN OMEGA, S. Tr. T.                "
    printfn "========================================"
    printf "Loading AI System"
    for i = 1 to 5 do
        printf "."
        System.Threading.Thread.Sleep(300)
    printfn "\n✅ AI System Ready!"
    printfn "\nTekan Enter untuk memulai..."
    Console.ReadLine() |> ignore
    
    try
        mainLoop()
    with
    | ex -> 
        printfn "\n❌ Error: %s" ex.Message
        printfn "Tekan Enter untuk keluar..."
        Console.ReadLine() |> ignore
    
    0 // Return code