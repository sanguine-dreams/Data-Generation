import React, { useEffect, useState } from 'react';
import './App.css';

const FieldGenerator = () => {
  const [AVAILABLE_GROUPS, setAvailableGroups] = useState([]);
  const [selectedFields, setSelectedFields] = useState([]);
  const [currentCategory, setCurrentCategory] = useState("");
  const [currentField, setCurrentField] = useState("");
  const [count, setCount] = useState(10);
  
  // New state for loading and status
  const [isGenerating, setIsGenerating] = useState(false);
  const [generationStatus, setGenerationStatus] = useState("");

  useEffect(() => {
    const fetchData = async () => {
      try {
        const response = await fetch('http://localhost:5000/api/fields');
        if (!response.ok) throw new Error("Failed to fetch fields");
        const data = await response.json();
        setAvailableGroups(data);
      } catch (error) {
        console.error("Error fetching fields:", error);
        setGenerationStatus("Error loading field definitions.");
      }
    };
    fetchData();
  }, []);

  const categories = [...new Set(AVAILABLE_GROUPS.map(g => g.category))];
  const availableFields = AVAILABLE_GROUPS.find(g => g.category === currentCategory)?.fields || [];

  const handleAddField = () => {
    if (!currentCategory || !currentField) {
      alert("Please select both a Type and a Sub-type.");
      return;
    }
    setSelectedFields([...selectedFields, { type: currentCategory, field: currentField, columnName: currentField }]);
    setCurrentField("");
  };

  const handleRemoveField = (index) => {
    const newFields = [...selectedFields];
    newFields.splice(index, 1);
    setSelectedFields(newFields);
  };

  const handleColumnNameChange = (index, newName) => {
    const newFields = [...selectedFields];
    newFields[index] = { ...newFields[index], columnName: newName };
    setSelectedFields(newFields);
  };

  const payload = {
    fields: selectedFields,
    count: parseInt(count) || 0
  };

  const isButtonDisabled = !currentCategory || !currentField;

  // --- NEW: The Send to Backend Logic ---
    const handleSendToBackend = async () => {
    if (selectedFields.length === 0) {
      alert("Please add at least one field.");
      return;
    }

    setIsGenerating(true);
    setGenerationStatus("Generating Excel file...");

    try {
      const response = await fetch('http://localhost:5000/api/generate', {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json'
        },
        body: JSON.stringify(payload)
      });

      if (!response.ok) {
        const errorText = await response.text();
        throw new Error(`Server error: ${response.status} - ${errorText}`);
      }

      // 1. Get the response as a Blob (Binary Large Object)
      const blob = await response.blob();

      // 2. Create a temporary URL for the Blob
      const url = window.URL.createObjectURL(blob);
      
      // 3. Create a hidden link element to trigger the download
      const link = document.createElement('a');
      link.href = url;
      
      // Extract filename from the Content-Disposition header or fallback
      const disposition = response.headers.get('Content-Disposition');
      let filename = 'generated-data.xlsx';
      if (disposition) {
        const filenameMatch = disposition.match(/filename="?([^"]+)"?/);
        if (filenameMatch) {
          filename = filenameMatch[1];
        }
      }
      
      link.download = filename;
      
      // 4. Append to body, click, and remove
      document.body.appendChild(link);
      link.click();
      document.body.removeChild(link);
      
      // 5. Revoke the URL to free up memory
      window.URL.revokeObjectURL(url);

      setGenerationStatus("Download started!");
      alert(`Success! The Excel file has been downloaded.`);

    } catch (error) {
      console.error("Generation failed:", error);
      setGenerationStatus("Error: Could not generate file.");
      alert("Failed to generate file. See console for details.");
    } finally {
      setIsGenerating(false);
    }
  };
  // Optional helper to download the result
  const downloadJson = (data) => {
    const blob = new Blob([JSON.stringify(data, null, 2)], { type: 'application/json' });
    const url = URL.createObjectURL(blob);
    const a = document.createElement('a');
    a.href = url;
    a.download = 'generated-data.json';
    a.click();
    URL.revokeObjectURL(url);
  };

  return (
    <div className="generator-container">
      <h2 className="generator-header">Dynamic Data Generator</h2>

      <div className="generator-grid">
        {/* LEFT: Input Form */}
        <div className="generator-card">
          <h3>Add Field</h3>
          {/* ... (Form code remains exactly the same) ... */}
          <div className="form-group">
            <label className="form-label">Type</label>
            <select 
              className="form-select"
              value={currentCategory}
              onChange={(e) => {
                setCurrentCategory(e.target.value);
                setCurrentField(""); 
              }}
            >
              <option value="">-- Select Type --</option>
              {categories.map(cat => (
                <option key={cat} value={cat}>{cat}</option>
              ))}
            </select>
          </div>

          <div className="form-group">
            <label className="form-label">Sub-type</label>
            <select 
              className="form-select"
              value={currentField}
              onChange={(e) => setCurrentField(e.target.value)}
              disabled={!currentCategory}
            >
              <option value="">-- Select Sub-type --</option>
              {availableFields.map(field => (
                <option key={field} value={field}>{field}</option>
              ))}
            </select>
          </div>

          <button 
            className={`btn-add ${isButtonDisabled ? 'disabled' : 'active'}`}
            onClick={handleAddField}
            disabled={isButtonDisabled}
          >
            Add Field
          </button>
        </div>

        {/* RIGHT: List & Preview */}
        <div className="generator-card">
          <h3>Selected Fields ({selectedFields.length})</h3>
          
          {selectedFields.length === 0 ? (
            <p className="empty-state">No fields added yet.</p>
          ) : (
            <ul className="field-list">
              {selectedFields.map((item, index) => (
                <li key={index} className="field-item">
                  <div style={{ display: 'flex', gap: '8px', alignItems: 'center', width: '100%' }}>
                    <div style={{ flex: 1 }}>
                      <div style={{ display: 'flex', gap: '8px', alignItems: 'center' }}>
                        <span className="field-name">{item.field}</span>
                        <span className="field-tag">{item.type}</span>
                      </div>
                      <div style={{ marginTop: '6px' }}>
                        <label style={{ fontSize: '12px', color: '#666' }}>Column name</label>
                        <input
                          type="text"
                          className="form-input"
                          value={item.columnName || ''}
                          onChange={(e) => handleColumnNameChange(index, e.target.value)}
                          style={{ marginTop: '4px' }}
                        />
                      </div>
                    </div>
                    <button 
                      className="btn-remove"
                      onClick={() => handleRemoveField(index)}
                    >
                      ✕
                    </button>
                  </div>
                </li>
              ))}
            </ul>
          )}

          <div className="divider"></div>

          <div className="form-group">
            <label className="form-label">Record Count</label>
            <input 
              type="number" 
              min="1"
              className="form-input"
              value={count}
              onChange={(e) => setCount(e.target.value)}
            />
          </div>

          
            
            <button 
              className="btn-send"
              onClick={handleSendToBackend}
              disabled={isGenerating || selectedFields.length === 0}
            >
              {isGenerating ? 'Generating...' : 'Send to Backend'}
            </button>
            
            {generationStatus && (
              <p style={{ marginTop: '10px', color: generationStatus.includes('Error') ? '#ff6b6b' : '#51cf66', fontSize: '14px' }}>
                {generationStatus}
              </p>
            )}
        
        </div>
      </div>
    </div>
  );
};

export default FieldGenerator;