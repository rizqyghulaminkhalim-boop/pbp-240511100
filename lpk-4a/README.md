# LKP 4A — RESTful API Sederhana dengan Express

API CRUD sederhana untuk data `items` (barang) menggunakan Node.js dan Express. Data disimpan di array **in-memory**, sehingga data kembali ke kondisi awal setiap kali server dijalankan ulang.

- **Nama:** Rizqy Ghulamin Khalim
- **NIM:** 240511100
- **Kelas:** TI24E

## Menjalankan

```bash
npm install
npm run dev     # mode pengembangan (nodemon, auto-restart)
# atau
npm start       # mode biasa (node server.js)
```

Server berjalan di `http://localhost:3000`.

## Struktur Data

```json
{ "id": 1, "nama": "Laptop", "harga": 8000000 }
```

| Field | Tipe   | Keterangan                               |
|-------|--------|------------------------------------------|
| id    | number | Dibuat otomatis oleh server              |
| nama  | string | Wajib diisi, tidak boleh kosong          |
| harga | number | Wajib diisi, angka tidak negatif         |

Data awal: `{id:1, Laptop, 8000000}` dan `{id:2, Mouse, 150000}`.

## Format Respons

Respons selalu berupa JSON.

```json
{ "sukses": true,  "data": { ... } }
{ "sukses": false, "pesan": "keterangan error" }
```

## Daftar Endpoint

| Method | Endpoint         | Fungsi          | Status sukses |
|--------|------------------|-----------------|---------------|
| GET    | `/api/items`     | Ambil semua data| 200           |
| GET    | `/api/items/:id` | Ambil 1 data    | 200           |
| POST   | `/api/items`     | Tambah data     | 201           |
| PUT    | `/api/items/:id` | Ubah data       | 200           |
| DELETE | `/api/items/:id` | Hapus data      | 200           |

### 1. GET /api/items

Mengambil seluruh item.

**Respons 200**

```json
{
  "sukses": true,
  "data": [
    { "id": 1, "nama": "Laptop", "harga": 8000000 },
    { "id": 2, "nama": "Mouse", "harga": 150000 }
  ]
}
```

### 2. GET /api/items/:id

Mengambil satu item berdasarkan `id`.

**Respons 200** — `GET /api/items/1`

```json
{ "sukses": true, "data": { "id": 1, "nama": "Laptop", "harga": 8000000 } }
```

**Respons 404** — id tidak ditemukan

```json
{ "sukses": false, "pesan": "Item tidak ditemukan" }
```

### 3. POST /api/items

Menambah item baru. `id` dibuat otomatis.

**Header:** `Content-Type: application/json`

**Body**

```json
{ "nama": "Keyboard", "harga": 300000 }
```

**Respons 201**

```json
{ "sukses": true, "data": { "id": 3, "nama": "Keyboard", "harga": 300000 } }
```

**Respons 400**

| Kondisi                              | Pesan                                   |
|--------------------------------------|-----------------------------------------|
| `nama` atau `harga` tidak dikirim    | `nama dan harga wajib diisi`            |
| `harga` bukan angka / negatif        | `harga harus berupa angka tidak negatif`|

### 4. PUT /api/items/:id

Mengubah item. Field yang tidak dikirim tidak diubah (pembaruan sebagian).

**Header:** `Content-Type: application/json`

**Body** (salah satu atau keduanya)

```json
{ "harga": 7500000 }
```

**Respons 200**

```json
{ "sukses": true, "data": { "id": 1, "nama": "Laptop", "harga": 7500000 } }
```

**Respons 400**

| Kondisi                        | Pesan                                   |
|--------------------------------|-----------------------------------------|
| `nama` dikirim tetapi kosong   | `nama tidak boleh kosong`               |
| `harga` bukan angka / negatif  | `harga harus berupa angka tidak negatif`|

**Respons 404** — `Item tidak ditemukan`

### 5. DELETE /api/items/:id

Menghapus item berdasarkan `id`.

**Respons 200**

```json
{ "sukses": true, "pesan": "Item berhasil dihapus" }
```

**Respons 404** — `Item tidak ditemukan`

## Kode Status HTTP

| Kode | Makna                                   | Digunakan pada                              |
|------|-----------------------------------------|---------------------------------------------|
| 200  | OK                                      | GET, PUT, DELETE berhasil                   |
| 201  | Created                                 | POST berhasil                               |
| 400  | Bad Request (input salah)               | POST / PUT dengan input tidak valid         |
| 404  | Not Found                               | id tidak ditemukan                          |

## Contoh dengan curl

```bash
curl http://localhost:3000/api/items
curl http://localhost:3000/api/items/1
curl -X POST http://localhost:3000/api/items -H "Content-Type: application/json" -d '{"nama":"Keyboard","harga":300000}'
curl -X PUT http://localhost:3000/api/items/1 -H "Content-Type: application/json" -d '{"harga":7500000}'
curl -X DELETE http://localhost:3000/api/items/2
```

## Catatan

- Data hanya ada di memori; restart server (termasuk reload otomatis oleh nodemon saat file diubah) mengembalikan data awal.
- Pengujian dilakukan dengan Postman (lihat screenshot pada laporan).
