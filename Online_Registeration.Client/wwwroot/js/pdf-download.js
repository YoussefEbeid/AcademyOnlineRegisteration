// PDF Download functionality
window.downloadPDF = function(htmlContent, filename) {
    try {
        // Create a new window with the HTML content
        const printWindow = window.open('', '_blank');
        printWindow.document.write(htmlContent);
        printWindow.document.close();
        
        // Wait for the content to load, then trigger print
        printWindow.onload = function() {
            printWindow.print();
        };
        
        // Alternative: Create a downloadable HTML file
        const blob = new Blob([htmlContent], { type: 'text/html' });
        const url = URL.createObjectURL(blob);
        const a = document.createElement('a');
        a.href = url;
        a.download = filename.replace('.pdf', '.html');
        document.body.appendChild(a);
        a.click();
        document.body.removeChild(a);
        URL.revokeObjectURL(url);
        
    } catch (error) {
        console.error('Error downloading PDF:', error);
        alert('Error generating PDF. Please try printing instead.');
    }
};

// Enhanced print functionality
window.printSchedule = function() {
    try {
        // Add print-specific styles
        const printStyles = `
            <style>
                @media print {
                    body { margin: 0; }
                    .no-print { display: none !important; }
                    .print-only { display: block !important; }
                    table { page-break-inside: avoid; }
                    .card { border: none !important; box-shadow: none !important; }
                    .btn { display: none !important; }
                }
            </style>
        `;
        
        // Add print styles to the document
        const styleElement = document.createElement('style');
        styleElement.innerHTML = printStyles;
        document.head.appendChild(styleElement);
        
        // Trigger print
        window.print();
        
        // Remove the print styles after printing
        setTimeout(() => {
            document.head.removeChild(styleElement);
        }, 1000);
        
    } catch (error) {
        console.error('Error printing schedule:', error);
        alert('Error printing schedule. Please try again.');
    }
};
