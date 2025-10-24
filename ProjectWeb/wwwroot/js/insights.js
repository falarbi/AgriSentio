/**
 * Insights and Charts Module
 * Handles data visualization using Chart.js for farm records
 */

class InsightsManager {
    constructor() {
        this.charts = {};
        this.records = [];
        this.timeframe = 90; // Default to last 90 days
        this.init();
    }

    init() {
        this.setupEventListeners();
    }

    setupEventListeners() {
        // Timeframe selector
        const timeframeSelect = document.getElementById('chartTimeframe');
        if (timeframeSelect) {
            timeframeSelect.addEventListener('change', (e) => {
                this.timeframe = e.target.value === 'all' ? 'all' : parseInt(e.target.value);
                this.updateCharts();
            });
        }
    }

    setRecords(records) {
        this.records = records || [];
        this.updateCharts();
        this.updateSummaryStats();
    }

    getFilteredRecords() {
        if (this.timeframe === 'all') {
            return this.records;
        }

        const cutoffDate = new Date();
        cutoffDate.setDate(cutoffDate.getDate() - this.timeframe);

        return this.records.filter(record => {
            if (!record.createdAt) return false;
            const recordDate = record.createdAt.toDate ? record.createdAt.toDate() : new Date(record.createdAt);
            return recordDate >= cutoffDate;
        });
    }

    updateCharts() {
        this.createYieldChart();
        this.createCropDistributionChart();
    }

    createYieldChart() {
        const ctx = document.getElementById('yieldChart');
        if (!ctx) return;

        const filteredRecords = this.getFilteredRecords();
        
        if (filteredRecords.length === 0) {
            this.showChartMessage(ctx, 'No data available for the selected timeframe');
            return;
        }

        // Group records by date and calculate total yield per day
        const yieldData = this.processYieldData(filteredRecords);

        // Destroy existing chart
        if (this.charts.yieldChart) {
            this.charts.yieldChart.destroy();
        }

        // Create new chart
        this.charts.yieldChart = new Chart(ctx, {
            type: 'line',
            data: {
                labels: yieldData.dates,
                datasets: [{
                    label: 'Yield (kg)',
                    data: yieldData.yields,
                    borderColor: '#38a169',
                    backgroundColor: 'rgba(56, 161, 105, 0.1)',
                    borderWidth: 3,
                    fill: true,
                    tension: 0.4,
                    pointBackgroundColor: '#38a169',
                    pointBorderColor: '#ffffff',
                    pointBorderWidth: 2,
                    pointRadius: 6,
                    pointHoverRadius: 8
                }]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                plugins: {
                    legend: {
                        display: false
                    },
                    tooltip: {
                        backgroundColor: 'rgba(45, 55, 72, 0.9)',
                        titleColor: '#ffffff',
                        bodyColor: '#ffffff',
                        borderColor: '#38a169',
                        borderWidth: 1,
                        cornerRadius: 8,
                        displayColors: false,
                        callbacks: {
                            title: function(context) {
                                return `Date: ${context[0].label}`;
                            },
                            label: function(context) {
                                return `Yield: ${context.parsed.y} kg`;
                            }
                        }
                    }
                },
                scales: {
                    x: {
                        grid: {
                            display: false
                        },
                        ticks: {
                            color: '#718096',
                            font: {
                                size: 12
                            }
                        }
                    },
                    y: {
                        beginAtZero: true,
                        grid: {
                            color: 'rgba(113, 128, 150, 0.1)'
                        },
                        ticks: {
                            color: '#718096',
                            font: {
                                size: 12
                            },
                            callback: function(value) {
                                return value + ' kg';
                            }
                        }
                    }
                },
                interaction: {
                    intersect: false,
                    mode: 'index'
                }
            }
        });
    }

    createCropDistributionChart() {
        const ctx = document.getElementById('cropChart');
        if (!ctx) return;

        const filteredRecords = this.getFilteredRecords();
        
        if (filteredRecords.length === 0) {
            this.showChartMessage(ctx, 'No data available for the selected timeframe');
            return;
        }

        // Process crop distribution data
        const cropData = this.processCropData(filteredRecords);

        // Destroy existing chart
        if (this.charts.cropChart) {
            this.charts.cropChart.destroy();
        }

        // Create new chart
        this.charts.cropChart = new Chart(ctx, {
            type: 'doughnut',
            data: {
                labels: cropData.crops,
                datasets: [{
                    data: cropData.counts,
                    backgroundColor: this.generateColors(cropData.crops.length),
                    borderWidth: 2,
                    borderColor: '#ffffff'
                }]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                plugins: {
                    legend: {
                        position: 'bottom',
                        labels: {
                            padding: 20,
                            usePointStyle: true,
                            font: {
                                size: 12
                            },
                            color: '#4a5568'
                        }
                    },
                    tooltip: {
                        backgroundColor: 'rgba(45, 55, 72, 0.9)',
                        titleColor: '#ffffff',
                        bodyColor: '#ffffff',
                        borderColor: '#38a169',
                        borderWidth: 1,
                        cornerRadius: 8,
                        callbacks: {
                            title: function(context) {
                                return context[0].label;
                            },
                            label: function(context) {
                                const total = context.dataset.data.reduce((a, b) => a + b, 0);
                                const percentage = ((context.parsed / total) * 100).toFixed(1);
                                return `${context.parsed} records (${percentage}%)`;
                            }
                        }
                    }
                },
                cutout: '70%'
            }
        });
    }

    processYieldData(records) {
        // Group records by date and sum yields
        const dateMap = new Map();
        
        records.forEach(record => {
            const date = record.createdAt ? 
                new Date(record.createdAt.toDate()).toISOString().split('T')[0] :
                new Date().toISOString().split('T')[0];
            
            const currentYield = dateMap.get(date) || 0;
            dateMap.set(date, currentYield + (record.yieldKg || 0));
        });

        // Sort by date and create arrays
        const sortedDates = Array.from(dateMap.keys()).sort();
        const dates = sortedDates.map(date => new Date(date).toLocaleDateString());
        const yields = sortedDates.map(date => dateMap.get(date));

        return { dates, yields };
    }

    processCropData(records) {
        const cropCount = {};
        
        records.forEach(record => {
            const crop = record.cropType || 'Unknown';
            cropCount[crop] = (cropCount[crop] || 0) + 1;
        });

        const crops = Object.keys(cropCount);
        const counts = Object.values(cropCount);

        return { crops, counts };
    }

    generateColors(count) {
        const baseColors = [
            '#38a169', // Primary green
            '#d69e2e', // Earth yellow
            '#dd6b20', // Earth orange
            '#8b5a3c', // Earth brown
            '#48bb78', // Light green
            '#f6ad55', // Light orange
            '#fc8181', // Light red
            '#9f7aea', // Purple
            '#4299e1', // Blue
            '#38b2ac'  // Teal
        ];

        const colors = [];
        for (let i = 0; i < count; i++) {
            colors.push(baseColors[i % baseColors.length]);
        }
        return colors;
    }

    updateSummaryStats() {
        const filteredRecords = this.getFilteredRecords();
        
        if (filteredRecords.length === 0) {
            this.clearSummaryStats();
            return;
        }

        // Calculate statistics
        const totalYield = filteredRecords.reduce((sum, record) => sum + (record.yieldKg || 0), 0);
        const averageYield = totalYield / filteredRecords.length;
        
        // Find most common crop
        const cropCount = {};
        filteredRecords.forEach(record => {
            const crop = record.cropType || 'Unknown';
            cropCount[crop] = (cropCount[crop] || 0) + 1;
        });
        
        const mostCommonCrop = Object.keys(cropCount).reduce((a, b) => 
            cropCount[a] > cropCount[b] ? a : b, 'None'
        );

        // Update UI
        const elements = {
            'avgYield': `${averageYield.toFixed(1)} kg`,
            'commonCrop': mostCommonCrop,
            'totalFarms': filteredRecords.length
        };

        Object.entries(elements).forEach(([id, value]) => {
            const element = document.getElementById(id);
            if (element) {
                element.textContent = value;
            }
        });
    }

    clearSummaryStats() {
        const elements = {
            'avgYield': '0 kg',
            'commonCrop': '-',
            'totalFarms': '0'
        };

        Object.entries(elements).forEach(([id, value]) => {
            const element = document.getElementById(id);
            if (element) {
                element.textContent = value;
            }
        });
    }

    showChartMessage(canvas, message) {
        const ctx = canvas.getContext('2d');
        ctx.clearRect(0, 0, canvas.width, canvas.height);
        
        ctx.font = '14px Inter';
        ctx.fillStyle = '#718096';
        ctx.textAlign = 'center';
        ctx.fillText(message, canvas.width / 2, canvas.height / 2);
    }

    // Export chart data as CSV
    exportChartData() {
        const filteredRecords = this.getFilteredRecords();
        
        if (filteredRecords.length === 0) {
            alert('No data to export');
            return;
        }

        let csvContent = 'Date,Farm Name,Crop Type,Yield (kg),Location,Disease Status\n';
        
        filteredRecords.forEach(record => {
            const date = record.createdAt ? 
                new Date(record.createdAt.toDate()).toLocaleDateString() : 'N/A';
            const diseaseStatus = record.diagnosis ? 
                (record.diagnosis.confidence > 0.8 ? 'Healthy' : 'Needs Attention') : 'Not Analyzed';
            
            csvContent += `${date},"${record.farmName}","${record.cropType}",${record.yieldKg},"${record.location}","${diseaseStatus}"\n`;
        });

        // Create and download file
        const blob = new Blob([csvContent], { type: 'text/csv' });
        const url = window.URL.createObjectURL(blob);
        const a = document.createElement('a');
        a.href = url;
        a.download = `farm-records-${new Date().toISOString().split('T')[0]}.csv`;
        document.body.appendChild(a);
        a.click();
        document.body.removeChild(a);
        window.URL.revokeObjectURL(url);
    }

    // Generate PDF report
    async generatePDFReport() {
        // This would require a PDF library like jsPDF
        // For now, show a message
        alert('PDF report generation will be implemented in a future update');
    }
}

// Initialize InsightsManager
let insightsManager;

document.addEventListener('DOMContentLoaded', () => {
    insightsManager = new InsightsManager();
    
    // Make export functions globally available
    window.exportChartData = () => insightsManager.exportChartData();
    window.generatePDFReport = () => insightsManager.generatePDFReport();
});

// Export for use in other modules
if (typeof module !== 'undefined' && module.exports) {
    module.exports = { InsightsManager };
}

// Global reference for use in other scripts
window.InsightsManager = InsightsManager;