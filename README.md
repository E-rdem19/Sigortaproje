# 🌟 Sigorta Bilgi Yönetim Sistemi (Insurance Information Management System)

Bu proje, temel sigorta işlemlerini (Müşteri, Poliçe ve Teklif oluşturma/sorgulama) yönetmek üzere tasarlanmış, **Java ve Spring Boot** tabanlı bir **RESTful API** örneğidir. Bir Backend Geliştiricisi olarak, katmanlı mimari, veri tabanı ilişkileri ve API geliştirme yetkinliğimi sergilemektedir.

| 🎯 **Proje Amacı** | Sigorta işlemlerini yöneten, hızlı, güvenilir ve sürdürülebilir bir arka uç (backend) altyapısı kurmak. |
| :--- | :--- |

---

## ⚙️ Teknolojiler ve Altyapı (Tech Stack)

Bu projede kullanılan ana teknoloji ve araçlar:

| Kategori | Teknoloji / Araç | Kullanım Amacı |
| :--- | :--- | :--- |
| **Backend Framework** | Java 17 | Projenin ana programlama dili. |
| **Web Framework** | Spring Boot | Hızlı ve kolay API geliştirmek için ana framework (Dependency Injection, Otomatik Konfigürasyon). |
| **Veri Tabanı** | H2 Database (In-Memory) | Geliştirme ve test aşamalarında kullanılan gömülü veri tabanı. *(NOT: JDBC/JPA kullanımı sayesinde kolayca PostgreSQL veya MySQL gibi kalıcı veri tabanlarına geçiş yapabilecek şekilde tasarlanmıştır.)* |
| **API Test Aracı** | Postman / Swagger | API endpoint'lerinin test edilmesi ve belgelenmesi. |
| **Bağımlılık Yönetimi** | Maven | Proje bağımlılıklarının ve yapım sürecinin yönetimi. |

---

## 🚀 Özellikler ve Modüller

Proje aşağıdaki temel işlevleri ve teknik yaklaşımları içermektedir:

* **Katmanlı Mimari:** Proje, temiz kod (Clean Code) prensiplerine uygun olarak **Controller (API Girişi), Service (İş Mantığı), Repository (Veri Erişimi)** katmanlarına ayrılmıştır. Bu, kodun test edilebilirliğini ve sürdürülebilirliğini artırır.
* **Müşteri Yönetimi (`Customer`):**
    * Yeni müşteri kaydı oluşturma.
    * Mevcut müşterileri ID veya farklı kriterlere göre sorgulama.
* **Poliçe Yönetimi (`Policy`):**
    * Müşterilerle ilişkilendirilmiş yeni sigorta poliçesi oluşturma.
    * Poliçe bilgilerini sorgulama ve güncelleme.
* **Teklif Yönetimi (`Offer`):**
    * Farklı sigorta türleri için teklifler oluşturma ve yönetme.
* **Veri İlişkileri:** Müşteri, Poliçe ve Teklif modelleri arasında **ilişkisel veri tabanı prensipleri** kullanılarak bağlantı kurulmuştur (One-to-Many/Many-to-One).

---

## 🛠️ Yerel Kurulum ve Çalıştırma

Projeyi yerel makinenizde çalıştırmak için aşağıdaki adımları takip edin:

1.  **Gereksinimler:**
    * Java 17 veya üzeri (JDK)
    * Maven
    * Herhangi bir IDE (IntelliJ IDEA, VS Code vb.)

2.  **Klonlama:** Depoyu yerel makinenize klonlayın:
    ```bash
    git clone [https://github.com/E-rdem19/Sigortaproje.git](https://github.com/E-rdem19/Sigortaproje.git)
    cd Sigortaproje
    ```

3.  **Çalıştırma:** Projeyi Maven kullanarak başlatın:
    ```bash
    mvn spring-boot:run
    ```
    Uygulama varsayılan olarak `http://localhost:8080` adresinde başlayacaktır.

---

## 🧪 API Endpoint Örnekleri

Uygulama çalıştıktan sonra, bu endpoint'ler Postman gibi bir API test aracı ile test edilebilir:

| Amaç | HTTP Metot | URL | Notlar |
| :--- | :--- | :--- | :--- |
| Yeni Müşteri Ekle | `POST` | `/api/v1/customers` | Body'de müşteri bilgileri (JSON) gereklidir. |
| Tüm Poliçeleri Getir | `GET` | `/api/v1/policies` | |
| ID ile Müşteri Sorgula | `GET` | `/api/v1/customers/{id}` | `{id}` yerine müşteri ID'si girilmelidir. |
| Yeni Poliçe Oluştur | `POST` | `/api/v1/policies` | Poliçe bilgileri ve ilgili müşteri ID'si gereklidir. |

---

## 📞 İletişim

* **Geliştirici:** Erdem Ertekin
* **E-posta:** erdemertekin7@gmail.com
