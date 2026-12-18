-- =====================================================================
-- Database aplikasi kasir "eyala"
-- FILE FINAL - satu-satunya file yang perlu di-import.
-- Cara pakai:
--   phpMyAdmin (XAMPP): tab Import -> pilih eyala.sql -> Go
--   baris perintah     : mysql -u root < eyala.sql
-- Catatan: skrip ini menghapus lalu membuat ulang database `eyala`
-- (DROP DATABASE IF EXISTS eyala), jadi aman dijalankan berkali-kali.
-- =====================================================================

DROP DATABASE IF EXISTS eyala;
CREATE DATABASE eyala CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci;
USE eyala;

-- ---------------------------------------------------------------------
-- Tabel jenis_menu
-- ---------------------------------------------------------------------
CREATE TABLE jenis_menu (
    id_jenis   VARCHAR(10)  NOT NULL,
    nama_jenis VARCHAR(100) NOT NULL,
    deskripsi  VARCHAR(255) NULL,
    PRIMARY KEY (id_jenis),
    UNIQUE KEY uq_jenis_nama (nama_jenis)
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- Tabel menu (FK ke jenis_menu, RESTRICT = jenis yang dipakai tidak bisa dihapus)
-- stok = persediaan per menu; CHECK menjamin stok tidak pernah negatif.
-- ---------------------------------------------------------------------
CREATE TABLE menu (
    id_menu   VARCHAR(10)   NOT NULL,
    nama_menu VARCHAR(100)  NOT NULL,
    id_jenis  VARCHAR(10)   NOT NULL,
    satuan    VARCHAR(30)   NULL,
    harga     DECIMAL(12,2) NOT NULL DEFAULT 0,
    stok      INT           NOT NULL DEFAULT 0,
    PRIMARY KEY (id_menu),
    UNIQUE KEY uq_menu_nama (nama_menu),
    KEY idx_menu_jenis (id_jenis),
    CONSTRAINT ck_menu_stok CHECK (stok >= 0),
    CONSTRAINT fk_menu_jenis FOREIGN KEY (id_jenis)
        REFERENCES jenis_menu (id_jenis)
        ON UPDATE CASCADE
        ON DELETE RESTRICT
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- Tabel pengguna (login, peran, status aktif)
-- ---------------------------------------------------------------------
CREATE TABLE pengguna (
    id_pengguna   INT           NOT NULL AUTO_INCREMENT,
    nama_lengkap  VARCHAR(100)  NOT NULL,
    username      VARCHAR(50)   NOT NULL,
    password      VARCHAR(255)  NOT NULL,
    peran         ENUM('KASIR','OWNER') NOT NULL DEFAULT 'KASIR',
    aktif         TINYINT(1)    NOT NULL DEFAULT 1,
    PRIMARY KEY (id_pengguna),
    UNIQUE KEY uq_pengguna_username (username)
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- Tabel transaksi
-- ---------------------------------------------------------------------
CREATE TABLE transaksi (
    id_transaksi   VARCHAR(30)   NOT NULL,
    tanggal        DATETIME      NOT NULL,
    nama_pelanggan VARCHAR(100)  NOT NULL,
    jenis_pesanan  ENUM('DINE IN','TAKE AWAY') NOT NULL DEFAULT 'DINE IN',
    nomor_meja     VARCHAR(10)   NULL,
    metode_bayar   ENUM('TUNAI','QRIS') NOT NULL DEFAULT 'TUNAI',
    id_kasir       INT           NULL,
    grand_total    DECIMAL(14,2) NOT NULL DEFAULT 0,
    bayar          DECIMAL(14,2) NOT NULL DEFAULT 0,
    kembalian      DECIMAL(14,2) NOT NULL DEFAULT 0,
    PRIMARY KEY (id_transaksi),
    KEY idx_transaksi_kasir (id_kasir),
    CONSTRAINT fk_transaksi_kasir FOREIGN KEY (id_kasir)
        REFERENCES pengguna (id_pengguna)
        ON UPDATE CASCADE
        ON DELETE SET NULL
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- Tabel detail_transaksi (FK ke transaksi & menu)
-- ---------------------------------------------------------------------
CREATE TABLE detail_transaksi (
    id_detail    INT           NOT NULL AUTO_INCREMENT,
    id_transaksi VARCHAR(30)   NOT NULL,
    id_menu      VARCHAR(10)   NOT NULL,
    jumlah       INT           NOT NULL DEFAULT 1,
    harga_satuan DECIMAL(12,2) NOT NULL DEFAULT 0,
    sub_total    DECIMAL(14,2) NOT NULL DEFAULT 0,
    PRIMARY KEY (id_detail),
    KEY idx_detail_trx (id_transaksi),
    KEY idx_detail_menu (id_menu),
    CONSTRAINT fk_detail_transaksi FOREIGN KEY (id_transaksi)
        REFERENCES transaksi (id_transaksi)
        ON UPDATE CASCADE
        ON DELETE CASCADE,
    CONSTRAINT fk_detail_menu FOREIGN KEY (id_menu)
        REFERENCES menu (id_menu)
        ON UPDATE CASCADE
        ON DELETE RESTRICT
) ENGINE=InnoDB;

-- =====================================================================
-- Tabel penanda meja terpakai (dipakai FormTransaksi)
-- Mencatat nomor meja DINE IN yang sudah dipakai pada sebuah tanggal,
-- supaya nomor itu tidak muncul lagi di combo meja hari yang sama.
-- Tombol Reset Meja menghapus baris di sini agar nomor bisa dipakai lagi.
-- ---------------------------------------------------------------------
CREATE TABLE meja_terpakai (
    nomor_meja VARCHAR(10) NOT NULL,
    tanggal    DATE        NOT NULL,
    PRIMARY KEY (nomor_meja, tanggal)
) ENGINE=InnoDB;

-- =====================================================================
-- ---------------------------------------------------------------------
-- Akun awal (password teks biasa)
--   owner   / owner123   (Budi Setiawan, OWNER)
--   kasir01 / kasir123   (Putra, KASIR)
--   kasir02 / kasir123   (Dwi, KASIR)
-- ---------------------------------------------------------------------
INSERT INTO pengguna
    (nama_lengkap, username, password, peran, aktif)
VALUES
    ('Budi Setiawan', 'owner', 'owner123', 'OWNER', 1),
    ('Putra', 'kasir01', 'kasir123', 'KASIR', 1),
    ('Dwi', 'kasir02', 'kasir123', 'KASIR', 1);
-- Data contoh
-- =====================================================================

INSERT INTO jenis_menu (id_jenis, nama_jenis, deskripsi) VALUES
('JNS-001', 'NASI',          'Menu nasi dan penambahnya'),
('JNS-002', 'RAMEN',         'Ramen Ori / Pedas / Katsu'),
('JNS-003', 'MIE',           'Mie Judes/Barbar, Nyemek, Bangladesh, Ayam Geprek'),
('JNS-004', 'DIMSUM',        'Dimsum, ceker, gyoza, dan platter'),
('JNS-005', 'NASI AYAM POP', 'Nasi ayam pop dengan pilihan saus'),
('JNS-006', 'SNACK',         'Camilan, fries, dan toast'),
('JNS-007', 'ICE COFFEE',    'Kopi dingin'),
('JNS-008', 'ICE NON-COFFEE','Minuman dingin non-kopi'),
('JNS-009', 'HOT COFFEE',    'Kopi panas'),
('JNS-010', 'HOT DRINK',     'Minuman panas non-kopi'),
('JNS-011', 'PITCHER',       'Minuman satu pitcher'),
('JNS-012', 'ICE CREAM',     'Es krim per scoop'),
('JNS-013', 'ADD ON',        'Tambahan sambal, saus, dan topping');

INSERT INTO menu (id_menu, nama_menu, id_jenis, satuan, harga, stok) VALUES
-- NASI
('M-001', 'NASI TELUR DADAR',                        'JNS-001', 'Porsi',  13000, 100),
('M-002', 'NASI AYAM GEPREK',                        'JNS-001', 'Porsi',  18500, 100),
('M-003', 'NASI AYAM KATSU',                         'JNS-001', 'Porsi',  20000, 100),
-- RAMEN
('M-004', 'RAMEN ORI',                               'JNS-002', 'Porsi',  21500, 100),
('M-005', 'RAMEN PEDAS',                             'JNS-002', 'Porsi',  23500, 100),
('M-006', 'RAMEN EXTRA PEDAS',                       'JNS-002', 'Porsi',  24500, 100),
('M-007', 'RAMEN KATSU ORI',                         'JNS-002', 'Porsi',  26500, 100),
('M-008', 'RAMEN KATSU PEDAS',                       'JNS-002', 'Porsi',  28500, 100),
('M-009', 'RAMEN KATSU EXTRA PEDAS',                 'JNS-002', 'Porsi',  29500, 100),
-- MIE
('M-010', 'MIE JUDES/BARBAR LV 0-1',                 'JNS-003', 'Porsi',  13500, 100),
('M-011', 'MIE JUDES/BARBAR LV 2-3',                 'JNS-003', 'Porsi',  15500, 100),
('M-012', 'MIE JUDES/BARBAR LV 4-5',                 'JNS-003', 'Porsi',  17500, 100),
('M-013', 'MIE JUDES/BARBAR LV 6-7',                 'JNS-003', 'Porsi',  19500, 100),
('M-014', 'MIE JUDES/BARBAR LV 8',                   'JNS-003', 'Porsi',  21500, 100),
('M-015', 'MIE JUDES/BARBAR CHEESE LV 0',            'JNS-003', 'Porsi',  18500, 100),
('M-016', 'MIE NYEMEK',                              'JNS-003', 'Porsi',  15500, 100),
('M-017', 'MIE BANGLADESH',                          'JNS-003', 'Porsi',  19500, 100),
('M-018', 'MIE AYAM GEPREK LV 0-2',                  'JNS-003', 'Porsi',  20500, 100),
('M-019', 'MIE AYAM GEPREK LV 3-4',                  'JNS-003', 'Porsi',  21500, 100),
('M-020', 'MIE AYAM GEPREK LV 5-6',                  'JNS-003', 'Porsi',  22500, 100),
('M-021', 'MIE AYAM GEPREK LV 7-8',                  'JNS-003', 'Porsi',  23500, 100),
-- DIMSUM
('M-022', 'CEKER ORI',                               'JNS-004', 'Porsi',  12000, 100),
('M-023', 'CEKER PEDAS',                             'JNS-004', 'Porsi',  13000, 100),
('M-024', 'DIMSUM LUMPIA KULIT TAHU',                'JNS-004', 'Porsi',  13000, 100),
('M-025', 'GYOZA',                                   'JNS-004', 'Porsi',  13000, 100),
('M-026', 'DIMSUM SIOMAY ORI/PEDAS',                 'JNS-004', 'Porsi',  13000, 100),
('M-027', 'DIMSUM UDANG KEJU ORI/PEDAS',             'JNS-004', 'Porsi',  13000, 100),
('M-028', 'DIMSUM UDANG MAYO',                       'JNS-004', 'Porsi',  13000, 100),
('M-029', 'DIMSUM RAMBUTAN',                         'JNS-004', 'Porsi',  13000, 100),
('M-030', 'DIMSUM PANGSIT GORENG 3 PCS',             'JNS-004', 'Porsi',   9000, 100),
('M-031', 'DIMSUM PANGSIT GORENG 5 PCS',             'JNS-004', 'Porsi',  13000, 100),
('M-032', 'DIMSUM MENTAI',                           'JNS-004', 'Porsi',  16000, 100),
('M-033', 'PLATTER DIMSUM ORI',                      'JNS-004', 'Porsi',  35000, 100),
('M-034', 'PLATTER DIMSUM SPICY',                    'JNS-004', 'Porsi',  35000, 100),
-- NASI AYAM POP
('M-035', 'NASI AYAM POP (LAVA/BBQ/LAVA BBQ)',       'JNS-005', 'Porsi',  18000, 100),
('M-036', 'NASI AYAM POP (TERIYAKI/LAVA CHEESE/BLACKPAPER)', 'JNS-005', 'Porsi', 19000, 100),
-- SNACK
('M-037', 'AYAM POP (LAVA/BBQ/LAVA BBQ)',            'JNS-006', 'Porsi',  10000, 100),
('M-038', 'AYAM POP (LAVA CHEESE/TERIYAKI/BLACKPAPER)','JNS-006','Porsi',  11000, 100),
('M-039', 'CIRENG',                                  'JNS-006', 'Porsi',  12500, 100),
('M-040', 'FRENCH FRIES',                            'JNS-006', 'Porsi',  12500, 100),
('M-041', 'TAHU BAKSO',                              'JNS-006', 'Porsi',  12500, 100),
('M-042', 'CHICKEN KATSU MENTAI',                    'JNS-006', 'Porsi',  16000, 100),
('M-043', 'CHICKEN KATSU CHEESE',                    'JNS-006', 'Porsi',  18500, 100),
('M-044', 'FRENCH FRIES CHEESE',                     'JNS-006', 'Porsi',  18500, 100),
('M-045', 'TOAST KAYA',                              'JNS-006', 'Porsi',  13000, 100),
('M-046', 'TOAST STRAWBERRY',                        'JNS-006', 'Porsi',  13000, 100),
('M-047', 'PLATTER SNACK',                           'JNS-006', 'Porsi',  25000, 100),
-- ICE COFFEE
('M-048', 'ICE AMERICANO',                           'JNS-007', 'Gelas',   7500, 100),
('M-049', 'ICE AMERICANO PEACH',                     'JNS-007', 'Gelas',   9500, 100),
('M-050', 'ICE COFFEE LATTE',                        'JNS-007', 'Gelas',  15000, 100),
('M-051', 'ICE AFFOGATO',                            'JNS-007', 'Gelas',  15000, 100),
('M-052', 'ES KOPI SUSU GULA AREN',                  'JNS-007', 'Gelas',  15000, 100),
('M-053', 'ICE VANILLA',                             'JNS-007', 'Gelas',  16000, 100),
('M-054', 'ICE SPANISH LATTE',                       'JNS-007', 'Gelas',  16000, 100),
('M-055', 'ICE SALTED CARAMEL',                      'JNS-007', 'Gelas',  16000, 100),
('M-056', 'ICE HAZELNUT LATTE',                      'JNS-007', 'Gelas',  16000, 100),
('M-057', 'ICE CARAMEL',                             'JNS-007', 'Gelas',  16000, 100),
('M-058', 'ICE BUTTERSCOTCH',                        'JNS-007', 'Gelas',  16000, 100),
('M-059', 'KOPI SUSU COKLAT',                        'JNS-007', 'Gelas',  17500, 100),
('M-060', 'CARAMEL MACCHIATO',                       'JNS-007', 'Gelas',  17500, 100),
-- ICE NON-COFFEE
('M-061', 'AIR MINERAL',                             'JNS-008', 'Botol',   6500, 100),
('M-062', 'ICE TEA',                                 'JNS-008', 'Gelas',   6500, 100),
('M-063', 'ICE LEMON TEA',                           'JNS-008', 'Gelas',   9000, 100),
('M-064', 'ES TEH TARIK',                            'JNS-008', 'Gelas',  11000, 100),
('M-065', 'ICE THAI TEA',                            'JNS-008', 'Gelas',  11000, 100),
('M-066', 'ICE GREEN THAI TEA',                      'JNS-008', 'Gelas',  12000, 100),
('M-067', 'ICE STRAWBERRY',                          'JNS-008', 'Gelas',  12000, 100),
('M-068', 'ICE GRAPEBERRY',                          'JNS-008', 'Gelas',  12000, 100),
('M-069', 'ICE LYCHEE TEA',                          'JNS-008', 'Gelas',  12500, 100),
('M-070', 'ICE PEACH TEA',                           'JNS-008', 'Gelas',  12500, 100),
('M-071', 'ICE PENYEJUK HATI',                       'JNS-008', 'Gelas',  13000, 100),
('M-072', 'ES COKLAT',                               'JNS-008', 'Gelas',  14000, 100),
('M-073', 'ICE MATCHA',                              'JNS-008', 'Gelas',  16000, 100),
('M-074', 'ICE RED VELVET SALTED CREAM',             'JNS-008', 'Gelas',  17000, 100),
('M-075', 'ICE DUBAI CHOCOLATE (PISTACHIO CREAM)',   'JNS-008', 'Gelas',  17500, 100),
('M-076', 'ICE MATCHA STRAWBERRY',                   'JNS-008', 'Gelas',  18000, 100),
-- HOT COFFEE
('M-077', 'KOPI KOPLAK',                             'JNS-009', 'Gelas',   6000, 100),
('M-078', 'HOT AMERICANO KOPI',                      'JNS-009', 'Gelas',   7000, 100),
('M-079', 'KOPI KOPLAK SUSU',                        'JNS-009', 'Gelas',   7500, 100),
('M-080', 'COFFEE LATTE HOT',                        'JNS-009', 'Gelas',   8500, 100),
('M-081', 'VANILLA LATTE HOT',                       'JNS-009', 'Gelas',   9000, 100),
('M-082', 'HAZELNUT HOT COFFEE',                     'JNS-009', 'Gelas',   9000, 100),
('M-083', 'GULA AREN HOT',                           'JNS-009', 'Gelas',   9000, 100),
('M-084', 'CARAMEL',                                 'JNS-009', 'Gelas',   9000, 100),
-- HOT DRINK
('M-085', 'HOT TEA',                                 'JNS-010', 'Gelas',   5000, 100),
('M-086', 'WEDANG JAHE',                             'JNS-010', 'Gelas',   6000, 100),
('M-087', 'WEDANG SUSU JAHE',                        'JNS-010', 'Gelas',   7000, 100),
('M-088', 'WEDANG UWUH',                             'JNS-010', 'Gelas',   7000, 100),
('M-089', 'HOT CHOCOLATE',                           'JNS-010', 'Gelas',   8500, 100),
-- PITCHER
('M-090', 'PITCHER ICE TEA',                         'JNS-011', 'Pitcher', 25000, 100),
('M-091', 'PITCHER ICE LEMON TEA',                   'JNS-011', 'Pitcher', 35000, 100),
('M-092', 'PITCHER ICE GREEN THAI TEA',              'JNS-011', 'Pitcher', 45000, 100),
('M-093', 'PITCHER ES KOPI SUSU GULA AREN',          'JNS-011', 'Pitcher', 40000, 100),
-- ICE CREAM
('M-094', 'ICE CREAM CHOCOLATE',                     'JNS-012', 'Scoop',   8500, 100),
('M-095', 'ICE CREAM STRAWBERRY',                    'JNS-012', 'Scoop',   8500, 100),
('M-096', 'ICE CREAM VANILLA',                       'JNS-012', 'Scoop',   8500, 100),
-- ADD ON
('M-097', 'SAMBAL KHAS MIJEOL',                      'JNS-013', 'Porsi',   5000, 100),
('M-098', 'SAMBAL BAWANG',                           'JNS-013', 'Porsi',   7500, 100),
('M-099', 'SAMBAL MATAH',                            'JNS-013', 'Porsi',   7500, 100),
('M-100', 'SAUS CHEESE',                             'JNS-013', 'Porsi',   6000, 100),
('M-101', 'SAUS BARBEQUE',                           'JNS-013', 'Porsi',   1000, 100),
('M-102', 'SAUS GARLIC',                             'JNS-013', 'Porsi',   3000, 100),
('M-103', 'SAUS MAYO',                               'JNS-013', 'Porsi',   3000, 100),
('M-104', 'SAUS CHILI OIL',                          'JNS-013', 'Porsi',   3000, 100),
('M-105', 'SAUS LAVA',                               'JNS-013', 'Porsi',   5000, 100),
('M-106', 'SAUS BBQ',                                'JNS-013', 'Porsi',   5000, 100),
('M-107', 'SAUS TARTAR',                             'JNS-013', 'Porsi',   5000, 100),
('M-108', 'SAUS TERIYAKI',                           'JNS-013', 'Porsi',   6000, 100),
('M-109', 'SAUS LAVA CHEESE',                        'JNS-013', 'Porsi',   6000, 100),
('M-110', 'SAUS BLACKPAPER',                         'JNS-013', 'Porsi',   6000, 100),
('M-111', 'SOSIS',                                   'JNS-013', 'Porsi',   5000, 100),
('M-112', 'SMOKED BEEF',                             'JNS-013', 'Porsi',   5000, 100),
('M-113', 'AYAM POP (TOPPING)',                      'JNS-013', 'Porsi',   5000, 100),
('M-114', 'TELUR DADAR',                             'JNS-013', 'Porsi',   6500, 100),
('M-115', 'TELUR CEPLOK',                            'JNS-013', 'Porsi',   6500, 100),
('M-116', 'AYAM KATSU (TOPPING)',                    'JNS-013', 'Porsi',  12000, 100),
('M-117', 'AYAM GEPREK (TOPPING)',                   'JNS-013', 'Porsi',  10000, 100),
('M-118', 'ICE CREAM ALL VARIAN RASA',               'JNS-013', 'Scoop',   3000, 100);

-- Selesai. 13 jenis menu, 118 menu, 3 pengguna. Database siap dipakai.

