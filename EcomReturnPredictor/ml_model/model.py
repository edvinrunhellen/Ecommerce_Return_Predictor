# model.py
import pandas as pd
from sklearn.model_selection import train_test_split
from sklearn.preprocessing import OneHotEncoder
from sklearn.compose import ColumnTransformer
from sklearn.pipeline import Pipeline
from sklearn.ensemble import RandomForestClassifier
from sklearn.metrics import classification_report
import joblib

# 1. Läs in CSV
df = pd.read_csv("ecommerce_returns_synthetic_data.csv")

# 2. Features & target
features = [
    "Product_Category",
    "Product_Price",
    "Order_Quantity",
    "User_Age",
    "User_Gender",
    "User_Location",
    "Payment_Method",
    "Shipping_Method",
    "Discount_Applied"
]
X = df[features]
y = df["Return_Status"].map({"Returned": 1, "Not Returned": 0})

# 3. Preprocessing (one-hot för kategoriska, passthrough för numeriska)
cat_cols = X.select_dtypes(include="object").columns
num_cols = X.select_dtypes(exclude="object").columns

preprocessor = ColumnTransformer([
    ("cat", OneHotEncoder(handle_unknown="ignore"), cat_cols),
    ("num", "passthrough", num_cols)
])

# 4. Train/test split
X_train, X_test, y_train, y_test = train_test_split(
    X, y, test_size=0.2, random_state=42, stratify=y
)

# 5. Pipeline med Random Forest
clf = Pipeline([
    ("prep", preprocessor),
    ("rf", RandomForestClassifier(
        n_estimators=200,
        random_state=42,
        n_jobs=-1
    ))
])

# 6. Träna
clf.fit(X_train, y_train)

# 7. Utvärdera
y_pred = clf.predict(X_test)
print(classification_report(y_test, y_pred))

# 8. Spara modellen
joblib.dump(clf, "return_predictor.pkl")
print("Modell sparad som return_predictor.pkl")
