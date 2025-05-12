declare var Chart: any;
let _myPieChart: any;

export async function addPiechart(dataSet:number[],labels:string[],title:string):Promise<void> {
    const canvas = document.getElementById(`myPieChart`) as HTMLCanvasElement;

    if (!canvas) {
        console.error('Canvas element niet gevonden!');
        return;
    }
    const ctx = canvas.getContext('2d');
    
    _myPieChart = new Chart(ctx, {
            type: 'pie', // Type chart
            data: {
                labels: labels,
                datasets: [{
                    data: dataSet, // 
                    backgroundColor: [
                        '#2ECC71',
                        '#FF3333',
                        '#36A2EB'
                    ],
                    borderWidth: 1
                }]
            },
            options: {
                responsive: true,       
                plugins: {
                    legend: {
                        position: 'bottom',
                        align: 'center', 
                        labels: {
                            boxWidth: 12,  
                            padding: 20,  
                            font: {
                                size: 12 
                            }
                        }
                    },
                    layout: {
                        padding: {
                            top: 20,
                            bottom: 20
                        }
                    },
                    title: {
                        display: false,
                        text: `${title}`
                    }
                }
            }
    });
}

export async function updatePiechart(dataSet:number[],title:string):Promise<void> {
    _myPieChart.data.datasets[0].data = dataSet;
    _myPieChart.options.plugins.title.text = title;
    _myPieChart.update();
}