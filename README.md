# TCP/IP Socket Chat Uygulaması (YMH 219 - Ek Uygulama Ödevi 3)

Bu proje, **Fırat Üniversitesi Teknoloji Fakültesi Yazılım Mühendisliği** bölümü **YMH 219 Nesne Tabanlı Programlama** dersi kapsamında C# Console Application ve `System.Net.Sockets` kütüphanesi kullanılarak geliştirilmiş istemci-sunucu (Client-Server) tabanlı mesajlaşma uygulamasıdır.

## Öğrenci Bilgileri
* **Ad Soyad:** Mohammed Moqbel Abduljalil Al Hemyari
* **Öğrenci No:** 240541605
* **Ders:** YMH 219 - Nesne Tabanlı Programlama

## Özellikler
* **Sunucu Modülü (`chat1`):** `TcpListener` kullanarak `127.0.0.1:8888` portu üzerinden istemci bağlantılarını dinler, gelen mesajları ekrana yazdırır ve onay yanıtı (`Message Received!`) gönderir.
* **İstemci Modülü (`chat2`):** `TcpClient` ile sunucuya bağlanarak kullanıcının girdiği mesajları gönderir ve sunucu yanıtlarını gerçek zamanlı olarak görüntüler.
* **Güvenli Çıkış:** İstemci tarafında `exit` komutu girildiğinde bağlantıyı sonlandırarak uygulamadan güvenli çıkış yapar.

## Ekran Görüntüleri
![Sunucu Başlatma Ekranı](screenshot1.png%20(4).png)
![Gerçek Zamanlı Mesajlaşma Çıktısı](screenshot2.png%20(4).png)
