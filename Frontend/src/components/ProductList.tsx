import React, { useState } from 'react';
import type { Product } from '../interfaces/product.interface';
import ProductForm from './ProductForm';

const ProductList = () => {
  const [products, setProducts] = useState<Product[]>([
    { id: 1, name: 'ข้าวผัด', category: 'อาหาร', price: 45, stock: 20, sku: 'FD001', createdAt: new Date() },
    { id: 2, name: 'น้ําส้ม', category: 'เครื่องดื่ม', price: 25, stock: 50, sku: 'DR001', createdAt: new Date() },
    { id: 3, name: 'สบู่', category: 'ของใช้', price: 35, stock: 0, sku: 'UT001', createdAt: new Date() },
    { id: 4, name: 'เสื้อยืด', category: 'เสื้อผ้า', price: 299, stock: 5, sku: 'CL001', createdAt: new Date() },
  ]);
  const [selectedCategory, setSelectedCategory] = useState<string>('ทั้งหมด');

  const categories = ['ทั้งหมด', 'อาหาร', 'เครื่องดื่ม', 'ของใช้', 'เสื้อผ้า'];

  const getFilteredProducts = selectedCategory === 'ทั้งหมด'
    ? products
    : products.filter(product => product.category === selectedCategory);

  const totalProducts = getFilteredProducts.length;
  const totalValue = getFilteredProducts.reduce((sum, product) => sum + product.price * product.stock, 0);

  const handleSell = (productId: number) => {
    setProducts((prevProducts) => {
      const updatedProducts = prevProducts.map((product) => {
        if (product.id === productId) {
          if (product.stock > 0) {
            alert(`ขายสินค้า ${product.name} สําเร็จ!`);
            return { ...product, stock: product.stock - 1 };
          } else {
            alert(`ไม่สามารถขายสินค้า ${product.name} ได้ เนื่องจากสินค้าหมด`);
          }
        }
        return product;
      });
    return updatedProducts;
    });
  };

  const handleAddProduct = (product: Omit<Product, 'id' | 'createdAt'>) => {
    setProducts((prev) => [
      ...prev,
      {
        ...product,
        id: prev.length > 0 ? prev[prev.length - 1].id + 1 : 1,
        createdAt: new Date(),
      },
    ]);
  };


  return (
    <div>
      <h2>Product List</h2>

      {/* Form to add product */}
      <ProductForm categories={categories} onAdd={handleAddProduct} products={products} />

      {/* Filter */}
      <div style={{ display: 'flex', justifyContent: 'center', width: '100%' }}>
        <div style={filterContainerStyle}>
          <label htmlFor="category-select" style={filterLabelStyle}>เลือกหมวดหมู่: </label>
          <select
            id="category-select"
            value={selectedCategory}
            onChange={(e) => setSelectedCategory(e.target.value)}
            style={filterSelectStyle}
          >
            {categories.map((category) => (
              <option key={category} value={category}>
                {category}
              </option>
            ))}
          </select>
        </div>
      </div>
      
      {/* Table */}
      <div style={{ overflowX: 'auto' }}>
        <table style={tableStyle}>
          <thead>
            <tr>
              <th style={thStyle}>รหัสสินค้า (SKU)</th>
              <th style={thStyle}>ชื่อสินค้า</th>
              <th style={thStyle}>หมวดหมู่</th>
              <th style={thStyle}>ราคา</th>
              <th style={thStyle}>สต็อก</th>
              <th style={thStyle}>การจัดการ</th>
            </tr>
          </thead>
          <tbody>
            {getFilteredProducts.map((product) => (
              <tr
                key={product.id}
                style={{
                  backgroundColor: product.stock === 0 ? '#ffcccc' : 'transparent',
                }}
              >
                <td style={tdStyle}>{product.sku}</td>
                <td style={tdStyle}>{product.name}</td>
                <td style={tdStyle}>{product.category}</td>
                <td style={tdStyle}>{product.price.toFixed(2)}</td>
                <td
                  style={{
                    ...tdStyle,
                    color: product.stock < 10 && product.stock > 0 ? 'red' : 'inherit',
                    fontWeight: product.stock < 10 && product.stock > 0 ? 'bold' : 'normal',
                  }}
                >
                  {product.stock}
                </td>
                <td style={tdStyle}>
                  <button
                    style={product.stock === 0 ? buttonDisabledStyle : buttonStyle }
                    onClick={() => handleSell(product.id)}
                    disabled={product.stock === 0}
                  >
                    ขาย
                  </button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
        <div style={{ marginTop: '16px', fontWeight: 'bold' }}>
          <p>จํานวนสินค้าทั้งหมด: {totalProducts}</p>
          <p>มูลค่ารวม: {totalValue.toFixed(2)} บาท</p>
        </div>
      </div>
    </div>
  );
};
export default ProductList;

const tableStyle: React.CSSProperties = {
  width: '100%',
  borderCollapse: 'collapse',
  border: '2px solid #333333',
  marginTop: '20px',
  boxShadow: '0 2px 8px rgba(0,0,0,0.1)',
};

const thStyle: React.CSSProperties = {
  border: '1px solid #333',
  color: 'white',
  backgroundColor: '#28a745',
  padding: '12px 8px',
  textAlign: 'center',
  fontWeight: 'bold',
};

const tdStyle: React.CSSProperties = {
  border: '1px solid #ddd',
  padding: '10px 8px',
  textAlign: 'center',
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

const filterContainerStyle: React.CSSProperties = {
  display: 'flex',
  alignItems: 'center',
  gap: 12,
  margin: '18px 0 24px 0',
  background: 'linear-gradient(90deg, #f1fcff 0%, #e0f7fa 100%)',
  borderRadius: 10,
  padding: '12px 20px',
  boxShadow: '0 1px 6px rgba(0,180,255,0.07)',
  maxWidth: 400,
};

const filterLabelStyle: React.CSSProperties = {
  fontWeight: 500,
  color: '#0096c7',
  fontSize: 16,
};

const filterSelectStyle: React.CSSProperties = {
  padding: '8px 16px',
  border: '1px solid #bde0fe',
  borderRadius: 6,
  fontSize: 15,
  background: '#fff',
  color: '#0077b6',
  outline: 'none',
  transition: 'border 0.2s',
  boxShadow: '0 1px 4px rgba(0,180,255,0.05)',
};
