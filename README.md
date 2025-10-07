# LINQ Pratik Projesi

Bu proje, C# dilinde LINQ sorgularını kullanarak rastgele oluşturulmuş bir sayı listesi üzerinde temel veri işleme işlemlerini gerçekleştirmeyi amaçlamaktadır.

## 🎯 Proje Amacı

- LINQ ile filtreleme (`Where`) ve dönüştürme (`Select`) işlemlerini öğrenmek
- Konsol uygulaması üzerinden çıktı üretmek
- C# dilinde temel algoritmik düşünmeyi geliştirmek

## 🔧 Kullanılan Teknolojiler

- .NET Core / .NET Framework (Console App)
- C# Programlama Dili
- Visual Studio IDE

## 📦 Kurulum ve Çalıştırma

1. Visual Studio'yu açın.
2. Yeni bir **Console App** projesi oluşturun.
3. `Program.cs` dosyasına aşağıdaki kodu yapıştırın:
   > Kod, rastgele -50 ile 50 arasında 10 sayı üretir ve LINQ ile filtreleme yapar.
4. Projeyi **F5** tuşu ile çalıştırın.

## 📋 Uygulama Özellikleri

- Rastgele 10 adet tam sayı üretimi
- Aşağıdaki LINQ sorgularının uygulanması:
  - Çift sayılar
  - Tek sayılar
  - Negatif sayılar
  - Pozitif sayılar
  - 15'ten büyük ve 22'den küçük sayılar
  - Listedeki sayıların kareleri

## 🧪 Örnek Çıktı

```text
Oluşturulan Liste:
-23, 12, 7, -5, 18, 0, 21, -30, 44, 3

Çift Sayılar:
12, 18, 0, -30, 44

Tek Sayılar:
-23, 7, -5, 21, 3

Negatif Sayılar:
-23, -5, -30

Pozitif Sayılar:
12, 7, 18, 21, 44, 3

15'ten büyük ve 22'den küçük sayılar:
18, 21

Sayıların Kareleri:
529, 144, 49, 25, 324, 0, 441, 900, 1936, 9
