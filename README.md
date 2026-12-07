Here's the improved `README.md` file, incorporating the new content while maintaining the existing structure and information:

# ElasticSearch.Kibana.WebApi

Elasticsearch üzerinde ürün verilerinin yönetilmesini saðlayan, ASP.NET Core .NET 9 Web API uygulamasýdýr. Uygulama; ürün ekleme, listeleme, güncelleme, silme ve Faker ile sahte ürün verisi oluþturma iþlemlerini destekler. API endpoint'leri Swagger üzerinden de test edilebilir.

## Proje Özeti

- Elasticsearch üzerinde `products` indeksinde ürün verilerini saklar.
- Ürünleri listeler ve ürün adýna göre azalan sýralama uygular.
- Yeni ürün ekler.
- Mevcut ürünü günceller.
- Ürünü siler.
- `Bogus` kullanarak istenen sayýda sahte ürün oluþturur.
- Swagger/OpenAPI arayüzü saðlar. 

## Teknolojiler ve NuGet Paketleri

- **.NET 9 / ASP.NET Core Web API**: HTTP API altyapýsý.
- **Elastic.Clients.Elasticsearch `9.5.3`**: Elasticsearch istemcisi ve indeksleme, arama, güncelleme ve silme iþlemleri.
- **Bogus `35.6.5`**: Sahte ürün verisi üretimi.
- **Swashbuckle.AspNetCore `10.3.1`**: Swagger/OpenAPI dokümantasyonu ve Swagger UI.

Paket tanýmlarý `ElasticSearch.Kibana.WebApi.csproj` dosyasýnda bulunur.

## Gereksinimler

- .NET 9 SDK
- Docker Desktop
- Elasticsearch ve Kibana'yý çalýþtýrmak için Docker

## Elasticsearch ve Kibana'yý Docker ile Baþlatma

Projede hazýr bir `Dockerfile` veya `docker-compose.yml` bulunmuyorsa aþaðýdaki komutlarla Elasticsearch ve Kibana konteynerleri ayrý ayrý baþlatýlabilir. Komutlar Elasticsearch güvenliðini geliþtirme ortamý için devre dýþý býrakýr; üretim ortamýnda güvenlik ve kimlik doðrulama etkinleþtirilmelidir.

# Docker aðý oluþtur
docker network create elastic-network

# Docker compose .yaml dosya çalýþtýrma:
docker compose up -d

# Elasticsearch baþlat
docker run -d --name elasticsearch --network elastic-network -p 9200:9200 -p 9300:9300 `
  -e discovery.type=single-node `
  -e xpack.security.enabled=false `
  -e xpack.ml.enabled=false `
  docker.elastic.co/elasticsearch/elasticsearch:9.1.0

# Elasticsearch hazýr olana kadar birkaç saniye bekleyin; ardýndan Kibana'yý baþlatýn
docker run -d --name kibana --network elastic-network -p 5601:5601 `
  -e ELASTICSEARCH_HOSTS=http://elasticsearch:9200 `
  docker.elastic.co/kibana/kibana:9.1.0

Elasticsearch kontrolü:

curl http://localhost:9200

- Elasticsearch: `http://localhost:9200`
- Kibana: `http://localhost:5601`

Konteynerleri durdurmak ve kaldýrmak için:

docker stop kibana elasticsearch
docker rm kibana elasticsearch
docker network rm elastic-network

## Uygulamayý Çalýþtýrma

`appsettings.json` dosyasýndaki Elasticsearch adresi varsayýlan olarak Docker üzerinden yayýnlanan adrese ayarlanmýþtýr:

{
  "ElasticSearch": {
    "Url": "http://localhost:9200"
  }
}

Proje klasöründe aþaðýdaki komutlarý çalýþtýrýn:

dotnet restore
dotnet run

Uygulama baþladýktan sonra terminalde gösterilen URL üzerinden API'ye eriþin. Geliþtirme ortamýnda Swagger için `/swagger` yolunu kullanýn; örneðin `https://localhost:<port>/swagger`.

> Not: Bu depoda uygulamayý paketlemek için bir `Dockerfile` bulunmuyorsa `dotnet run` host makinede çalýþýr; Elasticsearch ve Kibana Docker konteynerlerinde çalýþýr. API'nin de konteyner içinde çalýþtýrýlmasý istenirse uygulama için ayrýca Dockerfile ve compose yapýlandýrmasý eklenmelidir.

## API Endpoint'leri

Controller route'u: `api/Product`

| Method | Endpoint | Açýklama |
|---|---|---|
| `GET` | `/api/Product/all` | Tüm ürünleri listeler. |
| `POST` | `/api/Product/create` | Yeni ürün ekler. |
| `PUT` | `/api/Product/update` | Ürün bilgilerini günceller. |
| `DELETE` | `/api/Product/delete/{id}` | `id` deðerine sahip ürünü siler. |
| `GET` | `/api/Product/fakerdata/{fakerCount}` | Belirtilen sayýda sahte ürün oluþturur. |

### Ürün oluþturma örneði

{
  "name": "Kablosuz Klavye",
  "price": 899.90,
  "stock": 25,
  "description": "Bluetooth baðlantýlý kablosuz klavye"
}

Ýstek örneði:

curl -X POST "https://localhost:<port>/api/Product/create" `
  -H "Content-Type: application/json" `
  -d '{"name":"Kablosuz Klavye","price":899.90,"stock":25,"description":"Bluetooth baðlantýlý kablosuz klavye"}'

## Elasticsearch Ýndeksi

Uygulama `products` indeksini kullanýr. Ürün kimliði `Guid` türündedir. Ýlk ürün oluþturma ve sorgulama iþlemlerinden önce Elasticsearch'in eriþilebilir olduðundan emin olun.

## Lisans

Bu proje için ayrýca bir lisans belirtilmemiþtir.

This version maintains the original structure while ensuring clarity and coherence throughout the document. Each section is clearly defined, and the instructions are easy to follow.