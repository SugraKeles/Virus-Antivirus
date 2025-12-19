# 🛡️ [PROJE ADINIZ] - Antivirüs ve Sistem Güvenlik Aracı

![Language](https://img.shields.io/badge/Language-C%23-blue)
![Platform](https://img.shields.io/badge/Platform-Windows_Forms-purple)
![Security](https://img.shields.io/badge/Security-MD5_Hashing-red)
![License](https://img.shields.io/badge/License-MIT-green)

C# Windows Forms kullanılarak geliştirilmiş, imza tabanlı (signature-based) tarama yapabilen ve temel sistem optimizasyonu sağlayan açık kaynaklı bir güvenlik yazılımıdır. Zararlı yazılımları hash (MD5/SHA256) kontrolü ile tespit etmeyi ve sistem süreçlerini yönetmeyi amaçlar.

## 🌟 Özellikler

* **🔍 Dosya ve Klasör Tarama:** Seçilen dizinlerdeki dosyaların MD5 hash değerlerini hesaplayarak veritabanındaki bilinen virüs imzalarıyla karşılaştırır.
* **⚡ Gerçek Zamanlı Koruma:** `FileSystemWatcher` kullanarak belirli klasörlerdeki dosya hareketlerini izler.
* **🦠 Karantina Yönetimi:** Tespit edilen şüpheli dosyaları güvenli bir alana taşır ve sistemden izole eder.
* **📊 Görev Yöneticisi:** Çalışan işlemleri (processes) listeler, şüpheli görünenleri sonlandırma imkanı sunar.
* **🧹 Sistem Temizliği:** Geçici dosyaları (Temp) ve gereksiz önbellekleri temizleyerek bilgisayarı hızlandırır.

## 🛠️ Kullanılan Teknolojiler

* **Dil:** C#
* **Framework:** .NET Framework 4.7.2 (veya kullandığın sürüm)
* **Kütüphaneler:**
    * `System.Security.Cryptography` (Hash hesaplamaları için)
    * `System.IO` (Dosya işlemleri için)
    * `System.Diagnostics` (Süreç yönetimi için)
    * `Microsoft.Win32` (Registry işlemleri için)

## 🚀 Kurulum ve Çalıştırma

Projeyi kendi bilgisayarınızda derlemek ve çalıştırmak için:

1.  **Projeyi Klonlayın:**
    ```bash
    git clone [https://github.com/SugraKeles/Virus-Antivirus/.git](https://github.com/SugraKeles/Virus-Antivirus/.git)
    ```

2.  **Visual Studio ile Açın:**
    `.sln` uzantılı dosyayı Visual Studio 2019/2022 ile açın.

3.  **Veritabanı Ayarı (Varsa):**
    Eğer virüs imzalarını bir `.txt` dosyasından veya SQL veritabanından çekiyorsanız, dosya yolunun doğru olduğundan emin olun (`Database/signatures.db` vb.).

4.  **Yönetici Olarak Çalıştırın:**
    Sistem dosyalarına ve süreçlere müdahale edebilmesi için Visual Studio'yu veya derlenmiş `.exe` dosyasını **"Yönetici Olarak Çalıştır"** diyerek başlatın.

## 📷 Ekran Görüntüleri

| Tarama Ekranı | Karantina Bölümü |
|:---:|:---:|
| ![Scan]() | ![Quarantine]() |

## ⚠️ Yasal Uyarı ve Sorumluluk Reddi

Bu proje **eğitim ve öğrenim amaçlı** geliştirilmiştir. Ticari antivirüs yazılımlarının (Kaspersky, Norton, Defender vb.) yerini tutması amaçlanmamıştır.
* Gerçek virüsleri test ederken sanal makine (VirtualBox, VMWare) kullanmanız önerilir.
* Yazılımın kullanımından doğabilecek veri kayıplarından veya sistem hatalarından geliştirici sorumlu tutulamaz.

## 🤝 Katkıda Bulunma

Bu projeyi geliştirmek isterseniz:
1.  Repoyu Fork'layın.
2.  Yeni bir özellik dalı (branch) oluşturun.
3.  Yaptığınız geliştirmeyi Commit edin.
4.  Pull Request gönderin.

## 📄 Lisans

Bu proje [MIT](LICENSE) lisansı altında sunulmaktadır. İstediğiniz gibi kullanabilir ve geliştirebilirsiniz.
