import { Component } from '@angular/core';
import Chart from 'chart.js/auto';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs/internal/Observable';
import { environment } from '../../../../environments/environment';


@Component({
  selector: 'app-diagram',
  standalone: false,
  templateUrl: './diagram.component.html',
  styleUrl: './diagram.component.css'
})
export class DiagramComponent {
  charts = [
    { id: 'countryandpublishers', type: 'PIE', label: 'Country and Publishers' },
    { id: 'countryanddevelopers', type: 'PIE', label: 'Country and Developers' },
    { id: 'gradesandyaroslav', type: 'PIE', label: 'Grades and Yaroslav' },
    { id: 'gradesanddenys', type: 'PIE', label: 'Grades and Denys' },
    { id: 'yaroslavvsdenys', type: 'PIE', label: 'Yaroslav vs Denys' },
    { id: 'platforms', type: 'PIE', label: 'Platforms' },
    { id: 'years20th', type: 'PIE', label: 'Years 20th' },
    { id: 'years10th', type: 'PIE', label: 'Years 10th' },
    { id: 'years00th', type: 'PIE', label: 'Years 00th' },
    { id: 'years90th', type: 'PIE', label: 'Years 90th' },
    { id: 'yearsaverage', type: 'PIE', label: 'Years Average' },
    { id: 'seriecount', type: 'PIE', label: 'Serie Count' },
    { id: 'years', type: 'BAR', label: 'Years 90th - 20th' },
    { id: 'languages', type: 'PIE', label: 'Languages' },
    { id: 'mepurchasesbyyearinoriginalcurrency', type: 'BAR', label: 'mepurchasesbyyearinoriginalcurrency' },
    { id: 'mepurchasesbyyearinoriginUSD', type: 'BAR', label: 'mepurchasesbyyearinUSD' },
    { id: 'mecountpurchasesbyyear', type: 'BAR', label: 'mecountpurchasesbyyear' },
  ];

  usedTable: string = "none";
  tableData: any[] = [];
  tableData2: any[] = [];
  tableLabels: any[] = [];
  title: string = '';
  part_label: string = 'Games';
  diagram_label: string = '';
  tableColumns: string[] = [];
 
  constructor(private http: HttpClient) { }
 
  private apiUrl = `${environment.apiUrl}/Diagram/getDia`;
 
  getData(data: any): Observable<any> {
    return this.http.post(this.apiUrl, data);
  }
 
  public chart: any;
 
  buildChart(action: string, type: string, diagram_label: string) {
    this.tableData = [];
    this.tableData2 = [];
    this.tableLabels = [];
    this.tableColumns = [];
    this.usedTable = action;
    this.title = action;
    this.diagram_label = diagram_label;
    const data = { diagram: action };
 
    if (this.chart) {
      this.chart.destroy();
    }
 
    this.getData(data).subscribe(
      response => {
        console.log('Успешно:', response);
        this.tableData = response.data;
        this.tableData2 = response.data2;
        this.tableLabels = response.labels;

        if (type == 'PIE')
        {
          this.createPieChart();
        }
        else if (type == 'BAR')
        {
          this.createBarChart();
        }
      },
      error => {
        console.error('Ошибка:', error);
      }
    );
  }

  createPieChart(): void {
    this.chart = new Chart("MyChart", {
          type: 'pie',
          // type: 'doughnut',
          data: {
            labels: [...this.tableLabels],
            datasets: [{
              label: this.part_label,
              data: [...this.tableData],
              backgroundColor: [
                'rgb(255, 99, 132)',
                'rgb(54, 162, 235)',
                'rgb(255, 205, 86)',
                'rgb(75, 192, 192)',
                'rgb(153, 102, 255)',
                'rgb(255, 99, 132)',
                'rgb(54, 162, 235)',
                'rgb(255, 205, 86)',
                'rgb(75, 192, 192)',
                'rgb(153, 102, 255)',
                'rgb(255, 99, 132)',
                'rgb(54, 162, 235)',
                'rgb(255, 205, 86)',
                'rgb(75, 192, 192)',
                'rgb(153, 102, 255)',
                'rgb(255, 99, 132)',
                'rgb(54, 162, 235)',
                'rgb(255, 205, 86)',
                'rgb(75, 192, 192)',
                'rgb(153, 102, 255)'
              ],
              hoverOffset: 4
            }]
          },
          options: {
            responsive: true,
            maintainAspectRatio: false,
            plugins: {
              title: {
                display: true,
                text: this.diagram_label,
                font: {
                  size: 24,
                  weight: 'bold',
                  family: "'Helvetica Neue', 'Helvetica', 'Arial', sans-serif"
                },
                padding: {
                  top: 10,
                  bottom: 30
                }
              },
              legend: {
                display: false,
              /*  labels: {
                  font: {
                    size: 14,
                    family: "'Helvetica Neue', 'Helvetica', 'Arial', sans-serif"
                  }
                }*/
              }
            }
          }
        });
  }

  createBarChart(): void {
    const ctx = document.getElementById('MyChart') as HTMLCanvasElement;

    this.chart = new Chart(ctx, {
      type: 'bar',
      data: {
        labels: [...this.tableLabels],
        datasets: [{
          label: this.part_label,
          data: [...this.tableData],
          backgroundColor: 'rgba(75, 192, 192, 0.2)',
          borderColor: 'rgba(75, 192, 192, 1)',
          borderWidth: 1
        },
        {
          label: this.part_label,
          data: [...this.tableData2],
          backgroundColor: 'rgba(25, 182, 64, 0.2)',
          borderColor: 'rgba(39, 90, 60, 1)',
          borderWidth: 1
        }]
      },
      options: {
        scales: {
          y: {
            beginAtZero: true
          }
        }
      }
    });
  }
}
