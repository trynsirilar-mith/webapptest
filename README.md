# Web Application Test (IT01 - IT10)
ระบบบริหารจัดการข้อมูลและแบบทดสอบออนไลน์ พัฒนาด้วย .NET 8 และ Vue 3

## 🛠 Tech Stack
- **Backend:** ASP.NET Core 8 Web API
- **Frontend:** Vue 3 (Composition API), Pinia, Vite
- **Database:** SQLite
- **Styling:** Bootstrap 5
- **Libraries:** JsBarcode (Code 39), QRCode.js, Axios

## 🚀 ฟีเจอร์หลัก (10 Tasks)
1. **IT01:** ระบบจัดการข้อมูลพนักงาน พร้อมคำนวณอายุอัตโนมัติ
2. **IT02:** ระบบสมาชิกและ Authentication (JWT Token)
3. **IT03:** ระบบอนุมัติรายการ (Approval System) แบบกลุ่ม
4. **IT04:** ระบบลงทะเบียนโปรไฟล์พร้อมอัปโหลดรูป (Base64) และ Validation
5. **IT05:** ระบบบัตรคิวอิเล็กทรอนิกส์ (A0-Z9) พร้อมระบบป้องกันการกดซ้ำ (Concurrency Lock)
6. **IT06:** ระบบรหัสสินค้าและ Barcode (Code 39) พร้อม Input Masking
7. **IT07:** ระบบรหัสสินค้า 30 หลักและ QR Code พร้อมตรวจสอบข้อมูลซ้ำ
8. **IT08:** ระบบจัดการคลังข้อสอบ พร้อม Logic จัดเรียงลำดับใหม่ (Running Number)
9. **IT09:** ระบบ Comment ล็อกตัวตน (Blend 285) รองรับปุ่ม Enter
10. **IT10:** ระบบทำข้อสอบ ตรวจคำตอบ และบันทึกคะแนนลงฐานข้อมูล

## 📦 ขั้นตอนการติดตั้งและรัน

### 1. Backend (.NET 8)
1. ไปที่โฟลเดอร์ `Backend`
2. สั่งรัน Migration เพื่อสร้าง Database : dotnet ef database update
3. สั่งรัน Project: dotnet run

### 2. Frontend (Vue 3)
1. ไปที่โฟลเดอร์ Frontend
2. ติดตั้ง Dependencies: npm install
3. สร้างไฟล์ .env และกำหนด VITE_API_URL=http://localhost:XXXX/api
4. สั่งรัน Project: npm run dev

📝 หมายเหตุ
ข้อมูลผู้ใช้งานเบื้องต้น: ต้องสมัครสมาชิกผ่านหน้า IT 02-2 ก่อนเข้าใช้งานครั้งแรก
ฐานข้อมูล SQLite จะถูกเก็บไว้ในไฟล์ app.db