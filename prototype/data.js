// Local file edition. Sources: icons.svg and design/gear.json.
const symbols="<symbol id=\"home\" viewBox=\"0 0 24 24\"><path d=\"M2 11 12 2 22 11 20 11 20 22H14V15H10V22H4V11Z\"/></symbol>\n<symbol id=\"shirt\" viewBox=\"0 0 24 24\"><path d=\"M8 3 2 6 4 12 7 11V21H17V11L20 12 22 6 16 3Q12 10 8 3Z\"/></symbol>\n<symbol id=\"box\" viewBox=\"0 0 24 24\"><path d=\"M2 7H22V12H2Z M4 12V21H20V12 M8 7V4H16V7 M11 11H13V15H11Z\"/></symbol>\n<symbol id=\"shield\" viewBox=\"0 0 24 24\"><path d=\"M12 2 21 5 20 14 17 18 12 22 7 18 4 14 3 5Z M13 6 9 12H14L11 17\"/></symbol>\n<symbol id=\"cart\" viewBox=\"0 0 24 24\"><path d=\"M2 3H5L8 16H19L22 7H6 M9 20A1 1 0 1 0 11 20A1 1 0 1 0 9 20 M17 20A1 1 0 1 0 19 20A1 1 0 1 0 17 20\"/></symbol>\n<symbol id=\"group\" viewBox=\"0 0 24 24\"><path d=\"M9 13A4 4 0 1 1 9 5A4 4 0 1 1 9 13 M2 21V19Q2 15 9 15T16 19V21Z M16 5Q23 9 16 13 M18 15Q22 16 22 20\"/></symbol>\n<symbol id=\"cup\" viewBox=\"0 0 24 24\"><path d=\"M6 3H18V9Q18 15 12 16Q6 15 6 9Z M6 6H2Q2 12 7 12 M18 6H22Q22 12 17 12 M12 16V21 M7 21H17\"/></symbol>\n<symbol id=\"task\" viewBox=\"0 0 24 24\"><path d=\"M8 5H4V22H20V5H16 M8 3H16V7H8Z M8 14 11 17 16 11\"/></symbol>\n<symbol id=\"calendar\" viewBox=\"0 0 24 24\"><path d=\"M3 5H21V21H3Z M7 2V8 M17 2V8 M3 10H21 M9 15 11 17 15 13\"/></symbol>\n<symbol id=\"bell\" viewBox=\"0 0 24 24\"><path d=\"M5 10A7 7 0 0 1 19 10V14L21 17H3L5 14Z M10 20Q12 23 14 20\"/></symbol>\n<symbol id=\"gift\" viewBox=\"0 0 24 24\"><path d=\"M2 8H22V12H2Z M4 12V21H20V12 M12 8V21 M12 8Q4 8 5 4T12 8Q20 8 19 4T12 8\"/></symbol>\n<symbol id=\"flag\" viewBox=\"0 0 24 24\"><path d=\"M5 22V3 M5 4Q9 2 13 4T21 4V14Q18 16 13 14T5 14\"/></symbol>\n<symbol id=\"pass\" viewBox=\"0 0 24 24\"><path d=\"M2 6H22V10Q18 12 22 14V18H2V14Q6 12 2 10Z M12 9 13 11 15 11 13 13 13 15 12 14 10 15 10 13 9 11 11 11Z\"/></symbol>\n<symbol id=\"mail\" viewBox=\"0 0 24 24\"><path d=\"M2 5H22V19H2Z M3 6 12 13 21 6\"/></symbol>\n<symbol id=\"gear\" viewBox=\"0 0 24 24\"><path d=\"M10 2H14L15 5 18 4 21 7 20 10 23 11V14L20 15 21 18 18 21 15 20 14 22H10L9 20 6 21 3 18 4 15 1 14V11L4 10 3 7 6 4 9 5Z M8 12A4 4 0 1 0 16 12A4 4 0 1 0 8 12\"/></symbol>\n<symbol id=\"star\" viewBox=\"0 0 24 24\"><path d=\"M12 2 15 8 22 9 17 14 18 21 12 18 6 21 7 14 2 9 9 8Z\"/></symbol>\n<symbol id=\"gem\" viewBox=\"0 0 24 24\"><path d=\"M2 9 7 3H17L22 9 12 21Z M2 9H22 M12 21 8 9 12 3 16 9Z\"/></symbol>\n<symbol id=\"next\" viewBox=\"0 0 24 24\"><path d=\"M5 5 11 12 5 19 M13 5 19 12 13 19\"/></symbol>\n<symbol id=\"prev\" viewBox=\"0 0 24 24\"><path d=\"M21 12H3 M10 5 3 12 10 19\"/></symbol>\n<symbol id=\"plus\" viewBox=\"0 0 24 24\"><path d=\"M4 12H20 M12 4V20\"/></symbol>\n<symbol id=\"close\" viewBox=\"0 0 24 24\"><path d=\"M5 5 19 19 M5 19 19 5\"/></symbol>\n<symbol id=\"check\" viewBox=\"0 0 24 24\"><path d=\"M3 12 9 18 21 5\"/></symbol>\n<symbol id=\"chat\" viewBox=\"0 0 24 24\"><path d=\"M3 3H21V17H10L4 21V17H3Z M8 10H8.1 M12 10H12.1 M16 10H16.1\"/></symbol>\n<symbol id=\"turn\" viewBox=\"0 0 24 24\"><path d=\"M19 7A9 8 0 1 0 21 15 M20 2V8H14\"/></symbol>\n<symbol id=\"map\" viewBox=\"0 0 24 24\"><path d=\"M2 5 8 2 16 5 22 2V19L16 22 8 19 2 22Z M8 2V19 M16 5V22\"/></symbol>\n<symbol id=\"album\" viewBox=\"0 0 24 24\"><path d=\"M2 3H22V21H2Z M3 17 10 10 16 17 20 13 22 15 M15 8A1 1 0 1 0 17 8A1 1 0 1 0 15 8\"/></symbol>\n<symbol id=\"bolt\" viewBox=\"0 0 24 24\"><path d=\"M13 2 4 14H11L10 22 20 9H13Z\"/></symbol>\n<symbol id=\"lock\" viewBox=\"0 0 24 24\"><path d=\"M5 10H19V21H5Z M8 10V7A4 4 0 0 1 16 7V10 M12 14V17\"/></symbol>";
const gear=[
 {
  "id": 0,
  "name": "Pulse Blaster",
  "power": 16,
  "interval": 0.18,
  "capacity": 24,
  "recharge": 1.4,
  "role": "Nhịp đều, dễ làm quen",
  "tradeoff": "Thiếu sát thương tức thì",
  "skin": "Lam băng"
 },
 {
  "id": 1,
  "name": "Bubble Cannon",
  "power": 38,
  "interval": 0.8,
  "capacity": 6,
  "recharge": 1.9,
  "role": "Bong bóng nảy, phủ góc",
  "tradeoff": "Bay chậm",
  "skin": "Dâu soda"
 },
 {
  "id": 2,
  "name": "Star Launcher",
  "power": 46,
  "interval": 1.1,
  "capacity": 4,
  "recharge": 2.2,
  "role": "Sao vỡ theo vùng",
  "tradeoff": "Báo trước điểm rơi",
  "skin": "Sao mật"
 },
 {
  "id": 3,
  "name": "Crystal Beam",
  "power": 9,
  "interval": 0.1,
  "capacity": 30,
  "recharge": 2,
  "role": "Tích điểm khi giữ tâm",
  "tradeoff": "Mất nhịp khi né",
  "skin": "Thạch anh"
 },
 {
  "id": 4,
  "name": "Paint Blaster",
  "power": 12,
  "interval": 0.15,
  "capacity": 26,
  "recharge": 1.6,
  "role": "Gắn dấu màu ngắn",
  "tradeoff": "Tầm hiệu quả ngắn",
  "skin": "Kiwi"
 },
 {
  "id": 5,
  "name": "Plasma Glove",
  "power": 35,
  "interval": 0.65,
  "capacity": 5,
  "recharge": 1.5,
  "role": "Cú chạm năng lượng",
  "tradeoff": "Phải áp sát",
  "skin": "Cam điện"
 },
 {
  "id": 6,
  "name": "Energy Shield",
  "power": 100,
  "interval": 12,
  "capacity": 1,
  "recharge": 0,
  "role": "Chắn 100 trong 3 giây",
  "tradeoff": "Chỉ bảo vệ một hướng",
  "skin": "Băng hà"
 },
 {
  "id": 7,
  "name": "Healing Drone",
  "power": 8,
  "interval": 15,
  "capacity": 1,
  "recharge": 0,
  "role": "Hồi 8 HP/s trong 5 giây",
  "tradeoff": "Có thể bị ngắt",
  "skin": "Bạc hà"
 }
];
