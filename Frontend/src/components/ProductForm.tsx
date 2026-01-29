import React, { useState, useEffect } from 'react';
import type { Product } from '../interfaces/product.interface';

interface ProductFormProps {
  categories: string[];
  onAdd: (product: Omit<Product, 'id' | 'createdAt'>) => void;
  products: Product[];
}

const ProductForm: React.FC<ProductFormProps> = ({ categories, onAdd, products }) => {
  const [form, setForm] = useState({
    name: '',
    sku: '',
    price: '',
    stock: '',
    category: '',
  });
  const [errors, setErrors] = useState({
    name: '',
    sku: '',
    price: '',
    stock: '',
    category: '',
  });
  const [isValid, setIsValid] = useState(false);

  const validateForm = (formData = form) => {
    const newErrors = { name: '', sku: '', price: '', stock: '', category: '' };
    // Name validation
    if (!formData.name || formData.name.trim().length < 3) {
      newErrors.name = 'ชื่อสินค้าต้องมีอย่างน้อย 3 ตัวอักษร';
    }
    // SKU validation
    if (!formData.sku) {
      newErrors.sku = 'กรุณากรอก SKU';
    } else if (products.some(p => p.sku === formData.sku)) {
      newErrors.sku = 'SKU นี้ถูกใช้ไปแล้ว';
    }
    // Price validation
    if (!formData.price) {
      newErrors.price = 'กรุณากรอกราคา';
    } else if (isNaN(Number(formData.price)) || Number(formData.price) <= 0) {
      newErrors.price = 'ราคาต้องมากกว่า 0';
    }
    // Stock validation
    if (formData.stock === '') {
      newErrors.stock = 'กรุณากรอกสต็อก';
    } else if (isNaN(Number(formData.stock)) || Number(formData.stock) < 0) {
      newErrors.stock = 'สต็อกต้องมากกว่าหรือเท่ากับ 0';
    }
    // Category validation
    if (!formData.category) {
      newErrors.category = 'กรุณาเลือกหมวดหมู่';
    }
    setErrors(newErrors);
    setIsValid(Object.values(newErrors).every(e => !e));
  };

  useEffect(() => {
    const timer = setTimeout(() => {
      validateForm(form);
    }, 0);
    return () => clearTimeout(timer);
  // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [form, products]);

  const handleInputChange = (e: React.ChangeEvent<HTMLInputElement | HTMLSelectElement>) => {
    const { name, value } = e.target;
    setForm((prev) => ({ ...prev, [name]: value }));
  };

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    validateForm();
    if (!isValid) return;
    onAdd({
      name: form.name,
      sku: form.sku,
      price: parseFloat(form.price),
      stock: parseInt(form.stock, 10),
      category: form.category,
    });
    setForm({ name: '', sku: '', price: '', stock: '', category: '' });
  };

  return (
    <form onSubmit={handleSubmit} style={formStyle}>
      <h3 style={{ color: '#218838', marginBottom: 18 }}>เพิ่มสินค้าใหม่</h3>
      <div style={{ display: 'flex', gap: 18, flexWrap: 'wrap' }}>
        <div style={{ display: 'flex', flexDirection: 'column', flex: 1, minWidth: 180 }}>
          <label style={labelStyle}>ชื่อสินค้า</label>
          <input
            type="text"
            name="name"
            placeholder="ชื่อสินค้า"
            value={form.name}
            onChange={handleInputChange}
            style={inputStyle}
            required
          />
          <span style={errorStyle}>{errors.name}</span>
        </div>
        <div style={{ display: 'flex', flexDirection: 'column', flex: 1, minWidth: 120 }}>
          <label style={labelStyle}>SKU</label>
          <input
            type="text"
            name="sku"
            placeholder="SKU"
            value={form.sku}
            onChange={handleInputChange}
            style={inputStyle}
            required
          />
          <span style={errorStyle}>{errors.sku}</span>
        </div>
        <div style={{ display: 'flex', flexDirection: 'column', flex: 1, minWidth: 100 }}>
          <label style={labelStyle}>ราคา</label>
          <input
            type="number"
            name="price"
            placeholder="ราคา"
            value={form.price}
            onChange={handleInputChange}
            min={0}
            step="0.01"
            style={inputStyle}
            required
          />
          <span style={errorStyle}>{errors.price}</span>
        </div>
        <div style={{ display: 'flex', flexDirection: 'column', flex: 1, minWidth: 100 }}>
          <label style={labelStyle}>สต็อก</label>
          <input
            type="number"
            name="stock"
            placeholder="สต็อก"
            value={form.stock}
            onChange={handleInputChange}
            min={0}
            style={inputStyle}
            required
          />
          <span style={errorStyle}>{errors.stock}</span>
        </div>
        <div style={{ display: 'flex', flexDirection: 'column', flex: 1, minWidth: 140 }}>
          <label style={labelStyle}>หมวดหมู่</label>
          <select
            name="category"
            value={form.category}
            onChange={handleInputChange}
            style={selectStyle}
            required
          >
            <option value="">เลือกหมวดหมู่</option>
            {categories.filter(c => c !== 'ทั้งหมด').map((category) => (
              <option key={category} value={category}>{category}</option>
            ))}
          </select>
          <span style={errorStyle}>{errors.category}</span>
        </div>
        <div style={{ display: 'flex', flexDirection: 'column', justifyContent: 'flex-end', minWidth: 120 }}>
          <button
            type="submit"
            style={isValid ? buttonStyle : buttonDisabledStyle}
            disabled={!isValid}
          >
            เพิ่มสินค้า
          </button>
        </div>
      </div>
    </form>
  );
};

export default ProductForm;

const formStyle: React.CSSProperties = {
  marginBottom: 24,
  border: '1px solid #d0e7d6',
  background: 'linear-gradient(135deg, #f6fff8 0%, #e0ffe0 100%)',
  padding: 24,
  borderRadius: 12,
  boxShadow: '0 2px 8px rgba(0, 180, 80, 0.08)',
  maxWidth: 700,
  color: '#222', // set default text color to black
};
const labelStyle: React.CSSProperties = {
  fontWeight: 500,
  marginBottom: 4,
  color: '#222', // black
};
const inputStyle: React.CSSProperties = {
  padding: '8px 12px',
  border: '1px solid #b7e4c7',
  borderRadius: 6,
  fontSize: 15,
  background: '#fff',
  marginBottom: 2,
  outline: 'none',
  transition: 'border 0.2s',
  color: '#222', // black
};
const selectStyle = {
  ...inputStyle,
  color: '#222', // black
};
const errorStyle: React.CSSProperties = {
  color: '#e63946',
  fontSize: 12,
  minHeight: 18,
  marginBottom: 2,
};
const buttonStyle: React.CSSProperties = {
  background: 'linear-gradient(90deg, #38d996 0%, #43c767 100%)',
  color: '#222', // black
  border: 'none',
  borderRadius: 6,
  padding: '10px 24px',
  fontWeight: 600,
  fontSize: 16,
  cursor: 'pointer',
  marginTop: 8,
  boxShadow: '0 2px 8px rgba(60, 180, 80, 0.10)',
  transition: 'background 0.2s, box-shadow 0.2s',
  alignSelf: 'flex-end',
  opacity: 1,
};
const buttonDisabledStyle: React.CSSProperties = {
  ...buttonStyle,
  background: '#b7e4c7',
  color: '#222', // black
  cursor: 'not-allowed',
  boxShadow: 'none',
  opacity: 0.7,
};