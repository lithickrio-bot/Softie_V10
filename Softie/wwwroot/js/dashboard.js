document.addEventListener("DOMContentLoaded", function () {
  // Check if Chart.js is loaded
  if (typeof Chart === "undefined") {
    console.error(
      "Chart.js is not loaded. Please check the script tag in the view."
    );
    return;
  }

  // Get data from the global window object (set in the Razor view)
  const rawData = window.dashboardData;

  if (!rawData || rawData.length === 0) {
    console.log("No data available for dashboard charts.");
    return;
  }

  // The data comes in descending order (recent first).
  // For charts, we usually want time to flow left-to-right (oldest to newest).
  // So we create a reversed copy for the line/bar charts.
  const chartData = [...rawData].reverse();

  const labels = chartData.map((d) => `${d.PatientId} (${d.DateString})`);
  const peakData = chartData.map((d) => d.PeakPressure);
  const contactData = chartData.map((d) => d.ContactAreaPercent);

  // Common chart options for consistent styling
  const commonOptions = {
    responsive: true,
    interaction: {
      intersect: false,
      mode: 'index'
    },
    plugins: {
      tooltip: {
        backgroundColor: "rgba(0, 0, 0, 0.8)",
        titleColor: "#fff",
        bodyColor: "#fff",
        borderColor: "rgba(255, 255, 255, 0.2)",
        borderWidth: 1,
        cornerRadius: 8,
        padding: 12
      }
    }
  };

  // 1. Peak Pressure Chart (Line)
  const peakCtx = document.getElementById("peakPressureChart");
  if (peakCtx) {
    new Chart(peakCtx, {
      type: "line",
      data: {
        labels: labels,
        datasets: [
          {
            label: "Peak Pressure",
            data: peakData,
            borderColor: "#0d6efd", // Bootstrap Primary
            backgroundColor: "rgba(13, 110, 253, 0.1)",
            borderWidth: 3,
            tension: 0.4,
            fill: true,
            pointRadius: 4,
            pointBackgroundColor: "#fff",
            pointBorderColor: "#0d6efd",
            pointBorderWidth: 2,
            pointHoverRadius: 6,
            pointHoverBackgroundColor: "#0d6efd",
            pointHoverBorderColor: "#fff",
          },
        ],
      },
      options: {
        ...commonOptions,
        plugins: {
          ...commonOptions.plugins,
          legend: { display: false },
        },
        scales: {
          y: {
            beginAtZero: true,
            ticks: { 
              maxTicksLimit: 5,
              color: "#6c757d"
            },
            grid: {
              color: "rgba(108, 117, 125, 0.1)"
            }
          },
          x: {
            ticks: { 
              maxRotation: 45,
              minRotation: 0,
              color: "#6c757d",
              font: {
                size: 11
              }
            },
            grid: { display: false },
          },
        },
      },
    });
  }

  // 2. Contact Area Chart (Bar)
  const contactCtx = document.getElementById("contactAreaChart");
  if (contactCtx) {
    new Chart(contactCtx, {
      type: "bar",
      data: {
        labels: labels,
        datasets: [
          {
            label: "Contact Area %",
            data: contactData,
            backgroundColor: "#20c997", // Bootstrap Teal/Success-ish
            borderColor: "#20c997",
            borderWidth: 2,
            borderRadius: 6,
            borderSkipped: false,
          },
        ],
      },
      options: {
        ...commonOptions,
        plugins: {
          ...commonOptions.plugins,
          legend: { display: false },
        },
        scales: {
          y: {
            beginAtZero: true,
            max: 100,
            ticks: { 
              maxTicksLimit: 5,
              color: "#6c757d",
              callback: function(value) {
                return value + '%';
              }
            },
            grid: {
              color: "rgba(108, 117, 125, 0.1)"
            }
          },
          x: {
            ticks: { 
              maxRotation: 45,
              minRotation: 0,
              color: "#6c757d",
              font: {
                size: 11
              }
            },
            grid: { display: false },
          },
        },
      },
    });
  }

  // 3. Risk Distribution Chart (Doughnut)
  // Calculate risk counts from the raw data (recent sessions)
  // Thresholds: High >= 100, Medium >= 70, Low < 70 (Consistent with HomeController)
  let highRisk = 0;
  let mediumRisk = 0;
  let lowRisk = 0;

  rawData.forEach((d) => {
    if (d.PeakPressure >= 100) {
      highRisk++;
    } else if (d.PeakPressure >= 70) {
      mediumRisk++;
    } else {
      lowRisk++;
    }
  });

  const riskCtx = document.getElementById("riskPieChart");
  if (riskCtx) {
    new Chart(riskCtx, {
      type: "doughnut",
      data: {
        labels: ["High Risk", "Medium Risk", "Stable"],
        datasets: [
          {
            data: [highRisk, mediumRisk, lowRisk],
            backgroundColor: [
              "#dc3545", // Red
              "#fd7e14", // Orange
              "#198754", // Green
            ],
            borderWidth: 4,
            borderColor: "#fff",
            hoverBorderWidth: 6,
          },
        ],
      },
      options: {
        ...commonOptions,
        plugins: {
          ...commonOptions.plugins,
          legend: {
            position: "bottom",
            labels: {
              usePointStyle: true,
              padding: 20,
              color: "#6c757d",
              font: {
                size: 12
              },
              generateLabels: function(chart) {
                const data = chart.data;
                if (data.labels.length && data.datasets.length) {
                  const total = data.datasets[0].data.reduce((sum, value) => sum + value, 0);
                  if (total === 0) {
                      return data.labels.map((label, i) => ({
                          text: `${label}: 0 (0.0%)`,
                          fillStyle: data.datasets[0].backgroundColor[i],
                          hidden: false,
                          index: i
                      }));
                  }

                  return data.labels.map((label, i) => {
                    const dataset = data.datasets[0];
                    const value = dataset.data[i];
                    const percentage = ((value / total) * 100).toFixed(1);
                    return {
                      text: `${label}: ${value} (${percentage}%)`,
                      fillStyle: dataset.backgroundColor[i],
                      hidden: false,
                      index: i
                    };
                  });
                }
                return [];
              }
            },
          },
        },
        cutout: "70%",
        layout: {
          padding: 10
        }
      },
    });
  }

  // 4. Heatmap Visualization
  const heatmapContainer = document.getElementById('heatmapContainer');
  if (heatmapContainer && typeof h337 !== 'undefined') {
    const heatmapInstance = h337.create({
      container: heatmapContainer,
      radius: 50,
      maxOpacity: 0.8,
      minOpacity: 0.1,
      blur: 0.85,
      gradient: {
        '.1': 'blue',
        '.5': 'green',
        '.7': 'yellow',
        '.95': 'red'
      }
    });

    // Generate some simulated data points to look like a person sitting
    const generateHeatmapData = () => {
      const points = [];
      const width = heatmapContainer.clientWidth;
      const height = heatmapContainer.clientHeight;
      
      // Two main pressure points for sit bones
      const sitBone1 = { x: Math.round(width * 0.4), y: Math.round(height * 0.6), value: 90, radius: 60 };
      const sitBone2 = { x: Math.round(width * 0.6), y: Math.round(height * 0.65), value: 95, radius: 60 };

      // Thigh pressure areas
      const thigh1 = { x: Math.round(width * 0.35), y: Math.round(height * 0.3), value: 40, radius: 80 };
      const thigh2 = { x: Math.round(width * 0.65), y: Math.round(height * 0.35), value: 35, radius: 80 };

      // Function to generate a cluster of points around a center
      const generateCluster = (cx, cy, baseValue, radius, numPoints) => {
        for (let i = 0; i < numPoints; i++) {
          const angle = Math.random() * 2 * Math.PI;
          const r = Math.sqrt(Math.random()) * radius; // sqrt for more even distribution
          const x = Math.round(cx + r * Math.cos(angle));
          const y = Math.round(cy + r * Math.sin(angle));
          // Value decreases away from the center
          const value = Math.round(baseValue - (r / radius) * (baseValue * 0.5));
          points.push({ x, y, value });
        }
      };
      
      generateCluster(sitBone1.x, sitBone1.y, sitBone1.value, sitBone1.radius, 50);
      generateCluster(sitBone2.x, sitBone2.y, sitBone2.value, sitBone2.radius, 50);
      generateCluster(thigh1.x, thigh1.y, thigh1.value, thigh1.radius, 40);
      generateCluster(thigh2.x, thigh2.y, thigh2.value, thigh2.radius, 40);

      // Add some general noise
      for (let i = 0; i < 30; i++) {
          points.push({
              x: Math.round(Math.random() * width),
              y: Math.round(Math.random() * height),
              value: Math.round(Math.random() * 15)
          });
      }

      return {
        max: 100,
        data: points
      };
    };

    const heatmapData = generateHeatmapData();
    heatmapInstance.setData(heatmapData);

    let resizeTimer;
    window.addEventListener('resize', function() {
        clearTimeout(resizeTimer);
        resizeTimer = setTimeout(function() {
            // Redraw heatmap on resize
            heatmapInstance.setData(generateHeatmapData());
        }, 250);
    });
  } else {
      if (!heatmapContainer) console.error("Heatmap container not found.");
      if (typeof h337 === 'undefined') console.error("heatmap.js is not loaded.");
  }
});