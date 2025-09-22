from flask import Flask, request, jsonify
import joblib
import pandas as pd

app = Flask(__name__)

# Ladda din tränade RandomForest-modell
model = joblib.load("return_predictor.pkl")

@app.route("/predict", methods=["POST"])
def predict():
    try:
        data = request.get_json(force=True)
        app.logger.info(f"Received: {data}")

        # Map keys (case-insensitive) to the exact feature names
        key_map = {
            "product_category": "Product_Category",
            "product_price": "Product_Price",
            "order_quantity": "Order_Quantity",
            "user_age": "User_Age",
            "user_gender": "User_Gender",
            "user_location": "User_Location",
            "payment_method": "Payment_Method",
            "shipping_method": "Shipping_Method",
            "discount_applied": "Discount_Applied",
        }

        fixed = {}
        for k, v in data.items():
            low = k.lower()
            if low in key_map:
                fixed[key_map[low]] = v

        app.logger.info(f"Fixed for model: {fixed}")

        X = pd.DataFrame([fixed])
        pred = model.predict(X)[0]
        return jsonify({"predicted_return": bool(pred)})
    except Exception as e:
        app.logger.error(f"Prediction failed: {e}", exc_info=True)
        return jsonify({"error": str(e)}), 500
    
@app.route("/predict-batch", methods=["POST"])
def predict_batch():
    """
    Tar emot en JSON-array av ordrar (utan target).
    Returnerar en lista med bool (True/False) i samma ordning.
    """
    try:
        data = request.get_json(force=True)
        app.logger.info(f"Batch received: {len(data)} rows")

        fixed_rows = []
        for item in data:
            fixed = {}
            for k, v in item.items():
                low = k.lower()
                if low in key_map:               
                    fixed[key_map[low]] = v
            fixed_rows.append(fixed)

        X = pd.DataFrame(fixed_rows)
        preds = model.predict(X)
        return jsonify(preds.tolist())        
    except Exception as e:
        app.logger.error(f"Batch prediction failed: {e}", exc_info=True)
        return jsonify({"error": str(e)}), 500

    
if __name__ == "__main__":
    app.run(host="0.0.0.0", port=5010, debug=True)

