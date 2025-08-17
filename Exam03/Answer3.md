# วิเคราะห์และออกแบบจากความต้องการของลูกค้า

> **หมายเหตุ**
> 1. สามารถใช้เครื่องมือที่ถนัดในการเขียน diagram ได้ (ไม่จำเป็นต้องเขียนเป็น mermaid syntax ตามตัวอย่าง)
> 2. สามารถแนบไฟล์รูปเข้าไปในโฟลเดอร์ `Exam03` ได้ และใช้ markdown syntax อธิบายรูปประกอบการตอบคำถาม

## 1.จะออกแบบ REST API อย่างไร
* เขียนคำตอบลงตรงนี้
    #  User
        - Create 
            POST /api/create/user
            # Request
                {
                    "username": "U01",
                    "password": "1234",
                    "fullName": "User Test 01"
                }
            # Response 
                {
                    "user_id": "3F2504E0-4F89-41D3-9A0C-0305E82C3301",
                    "username": "U01",
                    "password": "1234",
                    "fullName": "User Test 01",
                    "createAt": "2025-08-15T15:32:00"
                }
        - Edit
            POST /api/update/user/
            # Request
                {
                    "user_id": "3F2504E0-4F89-41D3-9A0C-0305E82C3301",
                    "username": "U01",
                    "password": "000001",
                    "fullName": "User Test 01"
                }
            # Response 
                {
                    "user_id": "3F2504E0-4F89-41D3-9A0C-0305E82C3301",
                    "username": "U01",
                    "password": "000001",
                    "fullName": "User Test 01",
                    "createAt": "2025-08-15T15:32:00",
                    "message": "Update Password Success."
                }
        - Get Detail User
            GET /api/user/:user_id
            # Response 
                {
                    "user_id": "3F2504E0-4F89-41D3-9A0C-0305E82C3301",
                    "username": "U01",
                    "password": "000001",
                    "fullName": "User Test 01",
                    "createAt": "2025-08-15T15:32:00"
                }
    # Cart
        - Create Cart 
            POST /api/cartsList
            # Request:
            {
                "user_id": "3F2504E0-4F89-41D3-9A0C-0305E82C3301"
            }

            # Response
            {
                "cart_id": "B7E6B2C1-9D7A-4B5F-A0B5-FC77E81E5DFA",
                "user_id": "3F2504E0-4F89-41D3-9A0C-0305E82C3301",
                "products": [],
                "totalPrice": 0
            }
        - Add Production To Cart  
            POST /api/cart/:cart_id/product
            # Request:
            {
                "product_id": "6A2A3B90-AB1E-45CE-8A28-24F981CF2E6B",
                "quantity": 1
            }

            # Response
            {
                "cart_id": "B7E6B2C1-9D7A-4B5F-A0B5-FC77E81E5DFA",
                "user_id": "3F2504E0-4F89-41D3-9A0C-0305E82C3301",
                "products": [   
                                {
                                    "product_id": "6A2A3B90-AB1E-45CE-8A28-24F981CF2E6B",
                                    "type": "Digital Product",
                                    "catagary": "IT",
                                    "product_naem": "Mouse",
                                    "quantity": 1,
                                    "price": 120
                                }
                            ],
                "totalPrice": 120
            }
        - Edit / Delete Product 
            POST /api/cart/edit/product/:cart_id
            # Request:
            {
                "product_id": "6A2A3B90-AB1E-45CE-8A28-5555581CF2E6B",
                "quantity": 2
            }

            # Response
            {
                "cart_id": "B7E6B2C1-9D7A-4B5F-A0B5-FC77E81E5DFA",
                "user_id": "3F2504E0-4F89-41D3-9A0C-0305E82C3301",
                "products": [   
                               { 
                                    "product_id": "6A2A3B90-AB1E-45CE-8A28-5555581CF2E6B",
                                    "type": "Digital Product",
                                    "catagary": "IT",
                                    "product_naem": "Keyboard",
                                    "quantity": 2,
                                    "price": 80
                                }
                            ],
                "totalPrice": 80
            }

            POST /api/cart/delete/product/:cart_id
            # Request:
            {
                "product_id": "6A2A3B90-AB1E-45CE-8A28-5555581CF2E6B",
            }

            # Response
            {
                "cart_id": "B7E6B2C1-9D7A-4B5F-A0B5-FC77E81E5DFA",
                "user_id": "3F2504E0-4F89-41D3-9A0C-0305E82C3301",
                "products": [],
                "totalPrice": 0
            }
    # Product
        - Get All Product
            Get /api/product
            # Response
            {
                "products": [   
                                {
                                    "product_id": "6A2A3B90-AB1E-45CE-8A28-5555581CF2E6B",
                                    "type": "Digital Product",
                                    "catagary": "IT",
                                    "product_naem": "Keyboard",
                                    "quantity": 2,
                                    "price": 80
                                },
                                {
                                    "product_id": "6A2A3B90-AB1E-45CE-8A28-24F981CF2E6B",
                                    "type": "Digital Product",
                                    "catagary": "IT",
                                    "product_naem": "Mouse",
                                    "quantity": 1,
                                    "price": 120
                                }
                            ]
            }
        - Add Product
            POST /api/product/add
            # Request:
            [
                {
                    "product_name": "Monitor",
                    "catagary": "IT",
                    "type": "Digital Product",
                    "price": 12,059,
                    "stock": 10,
                }
            ]

            # Response
            [
                {
                    "product_id": "6A2A3B90-DDDR-45CE-8A28-24F9819F2E8B",
                    "product_name": "Monitor",
                    "catagary": "IT",
                    "type": "Digital Product",
                    "price": 12,059,
                    "stock": 10,
                }
            ]
    
    # Discount Code
        - Get List Discount
            GET /api/discount/list
            # Response
            [
                {
                    "code_id": "ASDSEFDF0GRSFDSDF",
                    "limit_use": 10,
                    "use": 2,
                    "expiry_date": "2025-09-30T00:00:00",
                    "type": percent,
                    "applicable_catagary": "ใช้ได้กับทุกประเภทสินค้า"
                },
                {
                    "code_id": "WFDSEFDF0GRSFDSDF",
                    "limit_use": 15,
                    "use": 5,
                    "expiry_date": "2025-10-30T00:00:00",
                    "type": percent,
                    "applicable_catagary": "ใช้ได้เฉพาะเครื่องดื่ม"
                }
            ]
    # Checkout
        - CheckOut Cart
            POST /api/checkout/order/:cartId
            # Request:
            {
                "user_id": "6A2A3B90-DDDR-45CE-8A28-24F9819F2E8B",
                "paymentMethod": "bank_transfer",
                "expiryDate": "2025-08-15T18:00:00"
            }

            # Response
            {
                "order_id": "6A2A3B90-DDDR-56OP-8A28-24F9819F2E8B",
                "status": "Paid",
                "totalPrice": 280,
                "Products": [   
                                {
                                    "product_id": "6A2A3B90-AB1E-45CE-8A28-5555581CF2E6B",
                                    "type": "Digital Product",
                                    "catagary": "IT",
                                    "product_naem": "Keyboard",
                                    "quantity": 2,
                                    "price": 80
                                },
                                {
                                    "product_id": "6A2A3B90-AB1E-45CE-8A28-24F981CF2E6B",
                                    "type": "Digital Product",
                                    "catagary": "IT",
                                    "product_naem": "Mouse",
                                    "quantity": 1,
                                    "price": 120
                                }
                            ]
                "shippingAddress": "76, 26 Chaeng Watthana Rd, Anusawari, Bang Khen, Bangkok 10220"
            }


## 2.จะใช้ Database อะไร และมี Schema อย่างไร
* เขียนคำตอบลงตรงนี้
    db: SQL Server 
    มีทั้งหมด 7 table 

        - Table User 
            |------------------|---------------------|----------------------|
            | Field            | Data Type           | Remark               |
            |------------------|---------------------|----------------------|
            | user_id          | uniqueidentifier    | NOT NULL   (PK)      |
            |------------------|---------------------|----------------------|
            | username         | Varchar(30)         |                      |
            |------------------|---------------------|----------------------|
            | password         | Varchar(30)         |                      |
            |------------------|---------------------|----------------------|
            | fullName         | Varchar(70)         |                      |
            |------------------|---------------------|----------------------|
            | createAt         | Date time           |                      |
            |------------------|---------------------|----------------------|

        - Table Product
            |------------------|---------------------|----------------------|
            | Field            | Data Type           | Remark               |
            |------------------|---------------------|----------------------|
            | product_id       | uniqueidentifier    | NOT NULL   (PK)      |
            |------------------|---------------------|----------------------|
            | product_name     | Varchar(30)         |                      |
            |------------------|---------------------|----------------------|
            | catagary         | Varchar(30)         |                      |
            |------------------|---------------------|----------------------|
            | type             | Varchar(30)         | * Physical, Digital  |
            |------------------|---------------------|----------------------|
            | price            | Float               |                      |
            |------------------|---------------------|----------------------|
            | stock            | Int                 |                      |
            |------------------|---------------------|----------------------|

        - Table Cart
            |------------------|---------------------|----------------------|
            | Field            | Data Type           | Remark               |
            |------------------|---------------------|----------------------|
            | cart_id          | uniqueidentifier    | NOT NULL    (PK)     |
            |------------------|---------------------|----------------------|
            | user_id          | uniqueidentifier    | NOT NULL    (FK)     |
            |------------------|---------------------|----------------------|
            | shipping_name    | Varchar(30)         |                      |
            |------------------|---------------------|----------------------|
            | shipping_phone   | Varchar(30)         |                      |
            |------------------|---------------------|----------------------|
            | shipping_address | Varchar(30)         |                      |
            |------------------|---------------------|----------------------|
            | code_discount    | Varchar(30)         |                      |
            |------------------|---------------------|----------------------|

        - Table Cart_list
            |------------------|---------------------|----------------------|
            | Field            | Data Type           | Remark               |
            |------------------|---------------------|----------------------|
            | cart_list_id     | uniqueidentifier    | NOT NULL    (PK)     |
            |------------------|---------------------|----------------------|
            | cart_id          | uniqueidentifier    | NOT NULL    (FK)     |
            |------------------|---------------------|----------------------|
            | product_id       | uniqueidentifier    | NOT NULL    (FK)     |
            |------------------|---------------------|----------------------|
            | quantity         | Flont               |                      |
            |------------------|---------------------|----------------------|
        
        - Table Order_list 
            |------------------|---------------------|----------------------|
            | Field            | Data Type           | Remark               |
            |------------------|---------------------|----------------------|
            | order_ist_id     | uniqueidentifier    | NOT NULL    (PK)     |
            |------------------|---------------------|----------------------|
            | user_id          | uniqueidentifier    | NOT NULL    (FK)     |
            |------------------|---------------------|----------------------|
            | product_id       | uniqueidentifier    | NOT NULL    (FK)     |
            |------------------|---------------------|----------------------|
            | quantity         | Int                 |                      |
            |------------------|---------------------|----------------------|
            | price            | Flont               |                      |
            |------------------|---------------------|----------------------|

        - Table Order 
            |------------------|---------------------|----------------------|
            | Field            | Data Type           | Remark               |
            |------------------|---------------------|----------------------|
            | order_id         | uniqueidentifier    | NOT NULL    (PK)     |
            |------------------|---------------------|----------------------|
            | user_id          | uniqueidentifier    | NOT NULL    (FK)     |
            |------------------|---------------------|----------------------|
            | order_ist_id     | uniqueidentifier    | NOT NULL    (FK)     |
            |------------------|---------------------|----------------------|
            | total_price      | Float               |                      |
            |------------------|---------------------|----------------------|
            | payment_method   | Varchar(30)         |                      |
            |------------------|---------------------|----------------------|
            | paid_at          | Datetime            |                      |
            |------------------|---------------------|----------------------|

        - Table discount_code 
            |-------------------|---------------------|----------------------|
            | Field             | Data Type           | Remark               |
            |-------------------|---------------------|----------------------|
            | code_id           | Varchar(15)         | NOT NULL    (PK)     |
            |-------------------|---------------------|----------------------|
            | limit_use         | int                 |                      |
            |-------------------|---------------------|----------------------|
            | use               | int                 |                      |
            |-------------------|---------------------|----------------------|
            | expiry_date       | Datetime            |                      |
            |-------------------|---------------------|----------------------|
            | type              | Varchar(30)         | * percent, fixed     |
            |-------------------|---------------------|----------------------|
            |applicable_catagary| Varchar(30)         |* ใช้ได้กับทุกประเภทสินค้า,|
            |                   |                     | ใช้ได้เฉพาะเครื่องดื่ม,    |
            |                   |                     | ใช้ได้เฉพาะเครื่องใช้ไฟฟ้า |
            |-------------------|---------------------|----------------------|

## 3.มีข้อควรระวังเรื่องอะไรบ้าง พร้อมเหตุผลประกอบ
* เขียนคำตอบลงตรงนี้
    - การสั่งซื้อของ Guest user ควรมีการสร้าง table temp user มาเก็บเพื่องานต่อการติดตามว่า Guest user เป็นใคร
      โดยอาจจะเก็บ ที่อยู่หรือ วันที่เข้ามาสั้งซื้อของใน user นั้นๆ
    - ถ้าอยากให้รอบรับการใช้งานหล่ย user ควรมรการจัดทำเรื่อง LoadBalancer เพื่อรองรับไม่ใช้ระบบล่ม 
    - การใช้งาน  discount code ก่อนมีการจ่ายเงินควร validate ประเภทการใช้งานหรือ วันหมดอายุก่อน 