CREATE DATABASE IF NOT EXISTS sahneo_db CHARACTER SET utf8mb4 COLLATE utf8mb4_turkish_ci;
USE sahneo_db;

CREATE TABLE IF NOT EXISTS users (
 id INT AUTO_INCREMENT PRIMARY KEY,
 full_name VARCHAR(120) NOT NULL,
 email VARCHAR(180) NOT NULL UNIQUE,
 password_hash CHAR(64) NOT NULL,
 role ENUM('customer','admin') NOT NULL DEFAULT 'customer',
 created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);
CREATE TABLE IF NOT EXISTS plays (
 id INT AUTO_INCREMENT PRIMARY KEY,
 title VARCHAR(180) NOT NULL,
 description TEXT NOT NULL,
 genre VARCHAR(80) NOT NULL,
 duration_minutes INT NOT NULL,
 age_limit VARCHAR(30) NOT NULL DEFAULT 'Genel',
 is_active BOOLEAN NOT NULL DEFAULT TRUE
);
CREATE TABLE IF NOT EXISTS halls (
 id INT AUTO_INCREMENT PRIMARY KEY,
 name VARCHAR(120) NOT NULL,
 row_count INT NOT NULL,
 seats_per_row INT NOT NULL
);
CREATE TABLE IF NOT EXISTS sessions (
 id INT AUTO_INCREMENT PRIMARY KEY,
 play_id INT NOT NULL,
 hall_id INT NOT NULL,
 starts_at DATETIME NOT NULL,
 ticket_price DECIMAL(10,2) NOT NULL,
 FOREIGN KEY(play_id) REFERENCES plays(id),
 FOREIGN KEY(hall_id) REFERENCES halls(id)
);
CREATE TABLE IF NOT EXISTS reservations (
 id INT AUTO_INCREMENT PRIMARY KEY,
 user_id INT NOT NULL,
 session_id INT NOT NULL,
 seat_code VARCHAR(8) NOT NULL,
 price DECIMAL(10,2) NOT NULL,
 status ENUM('Aktif','İptal') NOT NULL DEFAULT 'Aktif',
 active_seat_key VARCHAR(32) GENERATED ALWAYS AS (CASE WHEN status='Aktif' THEN CONCAT(session_id,':',seat_code) ELSE NULL END) STORED,
 created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
 FOREIGN KEY(user_id) REFERENCES users(id),
 FOREIGN KEY(session_id) REFERENCES sessions(id),
 UNIQUE KEY uq_active_seat (active_seat_key)
);




INSERT INTO plays(title,description,genre,duration_minutes,age_limit) VALUES
('Bir Delinin Hatıra Defteri','Tek kişilik etkileyici bir tiyatro oyunu. Bireyin toplumla ve kendi zihniyle çatışmasını sahneye taşıyor.','Dram',75,'13+'),
('Lüküs Hayat','Mizah ve müziği bir araya getiren klasik Türk tiyatrosu.','Müzikal Komedi',120,'Genel'),
('Küçük Prens','Dostluk, sevgi ve büyümek üzerine her yaştan izleyiciye seslenen sahne uyarlaması.','Aile',65,'Genel');
INSERT INTO halls(name,row_count,seats_per_row) VALUES ('Büyük Salon',8,10),('Küçük Salon',6,8);
INSERT INTO sessions(play_id,hall_id,starts_at,ticket_price) VALUES
(1,1,DATE_ADD(NOW(),INTERVAL 2 DAY),350.00),
(1,1,DATE_ADD(NOW(),INTERVAL 5 DAY),350.00),
(2,2,DATE_ADD(NOW(),INTERVAL 3 DAY),280.00),
(3,2,DATE_ADD(NOW(),INTERVAL 4 DAY),220.00);

