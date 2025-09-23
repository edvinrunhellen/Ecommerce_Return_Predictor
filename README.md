# EcomReturnPredictor

Full-stack .NET 8 MVC + Python/Flask project that predicts whether an e-commerce order will be returned.  
The solution has two main parts:

1. **.NET 8 MVC application** – handles CSV upload, stores data in SQLite, and displays predictions.
2. **Python/Flask API** – loads a pre-trained scikit-learn Random Forest model and returns predictions.

![Application Screenshot](docs/images/screenshot.png)

---

## Features

- Upload a CSV dataset **without** the `Return_Status` column.
- Orders are stored in a SQLite database via Entity Framework Core.
- All uploaded rows are automatically sent to a Flask server for prediction.
- Predictions are displayed immediately in the browser.

## Prerequisites

-Git
-.NET 8 SDK
-Python 3.10 or newer

## 1. Clone and Prepare the .NET App

git clone <repo-url>
cd EcomReturnPredictor
dotnet restore
dotnet ef database update # creates orders.db
dotnet watch run
The MVC app will run at https://localhost:5001 (default route is /Orders).

## 2. Train and Start the Flask API

cd ml_model
python3 -m venv .venv
source .venv/bin/activate  
pip install --upgrade pip
pip install pandas scikit-learn joblib flask faker

Train and save model:
python model.py

Run flask
python app.py

## 3. Using the Application

- Navigate to https://localhost:5001/Orders.
- Upload a CSV with the following headers (no Return_Status column):

Order_ID,Product_ID,User_ID,Order_Date,
Product_Category,Product_Price,Order_Quantity,
User_Age,User_Gender,User_Location,
Payment_Method,Shipping_Method,Discount_Applied

## Flask API Endpoints

POST /predict – Predict a single order.

POST /predict-batch – Predict a list of orders.

JSON format example:

{
"product_category": "Clothing",
"product_price": 499,
"order_quantity": 1,
"user_age": 30,
"user_gender": "Male",
"user_location": "City12",
"payment_method": "Credit Card",
"shipping_method": "Standard",
"discount_applied": 10
}

For production use, run Flask behind a production WSGI server (e.g., Gunicorn) or containerize it.
