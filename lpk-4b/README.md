# LKP 4B — Integrasi API Express dengan MongoDB Atlas

REST API CRUD untuk data `items` (barang) menggunakan Express, Mongoose, dan MongoDB Atlas. Berbeda dengan LKP 4A, data disimpan di database sehingga **tetap ada setelah server di-restart**.

- **Nama:** Rizqy Ghulamin Khalim
- **NIM:** 240511100
- **Kelas:** TI24E

## Struktur Project

```
lpk-4b/
├── .env.example      # contoh isi .env (tanpa kredensial asli)
├── .gitignore        # node_modules/ dan .env tidak ikut di-commit
├── package.json
├── server.js         # koneksi MongoDB + menjalankan server
├── models/
│   └── Item.js       # schema dan model Mongoose
└── routes/
    └── items.js      # endpoint CRUD
```

## Persiapan

### 1. MongoDB Atlas
1. Daftar di mongodb.com/cloud/atlas.
2. Buat cluster **Free Tier (M0)**.
3. Buat **database user** dan password (menu *Database Access*).
4. Tambahkan IP di *Network Access*. `0.0.0.0/0` hanya untuk development.
5. Klik **Connect → Drivers**, lalu salin connection string.

### 2. File `.env`
Salin `.env.example` menjadi `.env`, lalu isi dengan data Atlas Anda:

```
MONGODB_URI=mongodb+srv://<user>:<password>@<cluster>.mongodb.net/pbp_db
PORT=3000
```

> Jika password mengandung karakter khusus (misalnya `@`, `#`, `/`, atau `:`), ubah dulu ke bentuk URL-encoded (`@` → `%40`, `#` → `%23`).
> **Jangan pernah meng-commit `.env`.** File ini sudah dikecualikan lewat `.gitignore`.

### 3. Menjalankan

```bash
npm install
npm run dev     # mode pengembangan (nodemon)
# atau
npm start       # node server.js
```

Jika berhasil, terminal menampilkan:

```
✅ MongoDB terhubung
🚀 Server: http://localhost:3000
```

Server hanya dijalankan setelah koneksi ke MongoDB berhasil. Jika gagal, server berhenti dengan pesan `❌ Gagal koneksi MongoDB`.

## Model Data (`Item`)

| Field     | Tipe   | Aturan                                      |
|-----------|--------|---------------------------------------------|
| nama      | String | Wajib ("Nama wajib diisi")                  |
| harga     | Number | Wajib, minimal 0 ("Harga tidak boleh negatif") |
| kategori  | String | Opsional, default `"umum"`                  |
| _id       | ObjectId | Dibuat otomatis oleh MongoDB              |
| createdAt, updatedAt | Date | Dibuat otomatis (`timestamps: true`) |

Field di luar schema (misalnya `admin`) diabaikan dan tidak disimpan.

## Daftar Endpoint

| Method | Endpoint         | Fungsi                              | Status sukses |
|--------|------------------|-------------------------------------|---------------|
| GET    | `/api/items`     | Semua item (terbaru lebih dulu)     | 200           |
| GET    | `/api/items/:id` | Satu item berdasarkan `_id`         | 200           |
| POST   | `/api/items`     | Tambah item                         | 201           |
| PUT    | `/api/items/:id` | Ubah item (validasi dijalankan)     | 200           |
| DELETE | `/api/items/:id` | Hapus item                          | 200           |

`:id` adalah `_id` dari MongoDB (24 karakter heksadesimal), misalnya `6650f1c2a3b4c5d6e7f80912`.

### GET /api/items

```json
{
  "sukses": true,
  "jumlah": 2,
  "data": [
    { "_id": "…", "nama": "Mouse", "harga": 150000, "kategori": "aksesoris",
      "createdAt": "…", "updatedAt": "…", "__v": 0 },
    { "_id": "…", "nama": "Laptop", "harga": 8000000, "kategori": "umum",
      "createdAt": "…", "updatedAt": "…", "__v": 0 }
  ]
}
```

### GET /api/items/:id

**200**

```json
{ "sukses": true, "data": { "_id": "…", "nama": "Laptop", "harga": 8000000, "kategori": "umum" } }
```

**404** — `{ "sukses": false, "pesan": "Tidak ditemukan" }` (ID valid, tetapi tidak ada datanya)

**400** — `{ "sukses": false, "pesan": "ID tidak valid" }` (format ID salah)

### POST /api/items

Header: `Content-Type: application/json`

```json
{ "nama": "Laptop", "harga": 8000000 }
```

**201**

```json
{
  "sukses": true,
  "data": {
    "nama": "Laptop", "harga": 8000000, "kategori": "umum",
    "_id": "…", "createdAt": "…", "updatedAt": "…", "__v": 0
  }
}
```

**400** — `{ "sukses": false, "pesan": "<pesan validasi Mongoose>" }`

| Kondisi                    | Contoh pesan                                                  |
|----------------------------|---------------------------------------------------------------|
| `nama` tidak dikirim       | `Item validation failed: nama: Nama wajib diisi`              |
| `harga` tidak dikirim      | ``Item validation failed: harga: Path `harga` is required.``  |
| `harga` negatif            | `Item validation failed: harga: Harga tidak boleh negatif`    |
| `harga` bukan angka        | `Item validation failed: harga: Cast to Number failed for value "abc" …` |

### PUT /api/items/:id

Header: `Content-Type: application/json`. Hanya field yang dikirim yang diubah.

```json
{ "harga": 7500000 }
```

**200** — item setelah diubah (`updatedAt` ikut diperbarui)

**400** — validasi gagal, misalnya `Validation failed: harga: Harga tidak boleh negatif`

**404** — `Tidak ditemukan`

### DELETE /api/items/:id

**200** — `{ "sukses": true, "pesan": "Berhasil dihapus" }`

**404** — `Tidak ditemukan`; **400** — `ID tidak valid`

## Kode Status

| Kode | Makna                         | Digunakan pada                                    |
|------|-------------------------------|---------------------------------------------------|
| 200  | OK                            | GET, PUT, DELETE berhasil                         |
| 201  | Created                       | POST berhasil                                     |
| 400  | Bad Request                   | Validasi gagal atau format ID salah               |
| 404  | Not Found                     | Data dengan ID tersebut tidak ada                 |
| 500  | Internal Server Error         | Kegagalan saat mengambil semua data (GET /api/items) |

## Pemecahan Masalah

| Pesan error                                   | Penyebab dan solusi                                                                 |
|-----------------------------------------------|-------------------------------------------------------------------------------------|
| `bad auth : authentication failed`            | Username/password salah di `.env`, atau password belum di-URL-encode.               |
| `Could not connect ... IP ... not whitelisted`| Tambahkan IP Anda di *Network Access* pada Atlas.                                   |
| `querySrv ECONNREFUSED` / `ENOTFOUND`         | DNS tidak dapat membaca alamat `mongodb+srv`. Ganti DNS ke 8.8.8.8 atau 1.1.1.1, atau pakai connection string versi standar (`mongodb://…`) dari Atlas. |
| `The uri parameter ... must be a string`      | File `.env` tidak ditemukan atau `MONGODB_URI` belum diisi. Pastikan `.env` ada di folder yang sama dengan `server.js`. |

## Catatan Keamanan

- `.env` berisi kredensial database dan tidak boleh di-commit atau dibagikan.
- Akses `0.0.0.0/0` di Atlas mengizinkan semua alamat IP dan hanya layak untuk development. Untuk produksi, batasi ke IP tertentu.
