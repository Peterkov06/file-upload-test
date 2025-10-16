import React, { useState } from 'react'

const FileUploader = () => {
    const [file, setFile] = useState<File | null>(null)

    const handleUpload = async () => 
    {
        if (file)
        {
            console.log('Uploading file');
            const formData = new FormData();
            formData.append("file", file);
            try {
                const res = await fetch("https://localhost:7071/api/FileUpload/upload", {
                    method: "POST",
                    body: formData,
                })      
                console.log(res.statusText)
            } catch (error) {
                console.log(error)
            }
        }
    }

  return (
    <div>
        { <input type="file" onChange={(e) => {if (e.target.files) {setFile(e.target.files[0])}} }/> }
        {file && 
        (
            <div>
                <h3>File details</h3>
                <p>Name: {file.name}</p>
                <p>Type: {file.type}</p>
                <p>Size: {(file.size / 1024**2).toFixed(3)} mb</p>
            </div>
        )}
        {file &&
        (
            <button type='submit' onClick={handleUpload}>Upload a file</button>
        )
        }
    </div>
  )
}

export default FileUploader