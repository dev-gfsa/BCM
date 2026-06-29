/* charts.js */



  
var ctx = document.getElementById('myChart1');
var myChart = new Chart(ctx, {
  type: 'bar',
data: {
 labels:['إدارة المشاريع','إدارة الخدمات المساندة',''],
 datasets: [{
label:'احصائيات الموظفين حسب الإدارة',
data:[22,1,1,],
borderWidth: 1,
backgroundColor:'#2091CF',
}]
},
 options: {
                 scales: {
                     yAxes: [{
                         ticks: {
                             beginAtZero: true,
                             autoSkip: false
                         },
                         gridLines: {
                             offsetGridLines: true
                         }
                     }],
                    xAxes: [{
                      ticks: {
                        autoSkip: false
                      }
                    }]
                 }
             }
         });


  const labels2 = [
    'القسم ديمو رقم1',
    'القسم ديمو رقم1',
    'القسم ديمو رقم1',
    'القسم ديمو رقم1',
    'القسم ديمو رقم1',
    'القسم ديمو رقم1',
    'القسم ديمو رقم1',
    'القسم ديمو رقم1',
    'القسم ديمو رقم1',
    'القسم ديمو رقم1',
  ];
  
  const data2 = {
    labels: labels2,
    datasets: [{
      label: '',
      backgroundColor: '#F74F4F',
      borderColor: '#F74F4F',
      data: [19, 14, 8, 3, 3, 2, 2, 1, 1, 1],
      borderRadius: 25,
    },
  ],
    
  };
  
  const config2 = {
    type: 'bar',
    data: data2,
  };
  
    const myChart2 = new Chart(
      document.getElementById('myChart2'),
      config2,
    );

    const labels3 = [
      'القسم ديمو رقم3',
      'القسم ديمو رقم1',
      'القسم ديمو رقم1',
      'القسم ديمو رقم1',
      'القسم ديمو رقم1',
      'القسم ديمو رقم1',
      'القسم ديمو رقم1',
      'القسم ديمو رقم1',
      'القسم ديمو رقم1',
      'القسم ديمو رقم1',
    ];
    
    const data3 = {
      labels: labels3,
      datasets: [{
        label: '',
        backgroundColor: '#F76C4F',
        borderColor: '#F76C4F',
        data: [19, 14, 8, 3, 3, 2, 2, 1, 1, 1],
        borderRadius: 25,
      },
    ],
      
    };
    
    const config3 = {
      type: 'bar',
      data: data3,
    };
    
      const myChart3 = new Chart(
        document.getElementById('myChart3'),
        config3,
      );

      const labels4 = [
        'القسم ديمو رقم1',
        'القسم ديمو رقم1',
        'القسم ديمو رقم1',
        'القسم ديمو رقم1',
        'القسم ديمو رقم1',
        'القسم ديمو رقم1',
        'القسم ديمو رقم1',
        'القسم ديمو رقم1',
        'القسم ديمو رقم1',
        'القسم ديمو رقم1',
      ];
      
      const data4 = {
        labels: labels4,
        datasets: [{
          label: '',
          backgroundColor: '#2C698D',
          borderColor: '#2C698D',
          data: [19, 14, 8, 3, 3, 2, 2, 1, 1, 1],
          borderRadius: 25,
        },
      ],
        
      };
      
      const config4 = {
        type: 'bar',
        data: data4,
      };
      
        const myChart4 = new Chart(
          document.getElementById('myChart4'),
          config4,
        );

        const labels5 = [
          'القسم ديمو رقم1',
          'القسم ديمو رقم1',
          'القسم ديمو رقم1',
          'القسم ديمو رقم1',
          'القسم ديمو رقم1',
          'القسم ديمو رقم1',
          'القسم ديمو رقم1',
          'القسم ديمو رقم1',
          'القسم ديمو رقم1',
          'القسم ديمو رقم1',
        ];
        
        const data5 = {
          labels: labels5,
          datasets: [{
            label: '',
            backgroundColor: '#E2C500',
            borderColor: '#E2C500',
            data: [19, 14, 8, 3, 3, 2, 2, 1, 1, 1],
            borderRadius: 25,
          },
        ],
          
        };
        
        const config5 = {
          type: 'bar',
          data: data5,
        };
        
          const myChart5 = new Chart(
            document.getElementById('myChart5'),
            config5,
          );

          const data6 = {
            labels: [],
            datasets: [{
              label: '',
              data: [300, 50],
              backgroundColor: [
                '#F74F4F',
                '#4F86F7',
              ],
              hoverOffset: 4
            }]
          };

          const config6 = {
            type: 'doughnut',
            data: data6,
          };

          const myChart6 = new Chart(
            document.getElementById('myChart6'),
            config6,
          );

