
import { Component, OnDestroy } from '@angular/core';
import Chart from 'chart.js/auto';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../../environments/environment';

interface Diagram {
  id: string;
  type: 'PIE' | 'BAR';
  label: string;
  description: string;
}

@Component({
  selector: 'app-diagram',
  standalone: false,
  templateUrl: './diagram.component.html',
  styleUrl: './diagram.component.css'
})
export class DiagramComponent implements OnDestroy {

  charts: Diagram[] = [
    { id: 'countryandpublishers', type: 'PIE', label: 'Country and Publishers', description: 'Распределение издателей по странам' },
    { id: 'countryanddevelopers', type: 'PIE', label: 'Country and Developers', description: 'Распределение разработчиков по странам' },
    { id: 'gradesandyaroslav', type: 'PIE', label: 'Grades and Yaroslav', description: 'Распределение оценок Yaroslav' },
    { id: 'gradesanddenys', type: 'PIE', label: 'Grades and Denys', description: 'Распределение оценок Denys' },
    { id: 'yaroslavvsdenys', type: 'PIE', label: 'Yaroslav vs Denys', description: 'Сравнение оценок игроков' },
    { id: 'platforms', type: 'PIE', label: 'Platforms', description: 'Распределение игр по платформам' },
    { id: 'platformsdevicetype', type: 'PIE', label: 'Platforms Device Type', description: 'Распределение игр по типам устройств' },
    { id: 'years20th', type: 'PIE', label: 'Years 20th', description: 'Игры, выпущенные в 2000-х' },
    { id: 'years10th', type: 'PIE', label: 'Years 10th', description: 'Игры, выпущенные в 2010-х' },
    { id: 'years00th', type: 'PIE', label: 'Years 00th', description: 'Игры, выпущенные в 2000-х' },
    { id: 'years90th', type: 'PIE', label: 'Years 90th', description: 'Игры, выпущенные в 1990-х' },
    { id: 'yearsaverage', type: 'PIE', label: 'Years Average', description: 'Средние показатели по годам' },
    { id: 'seriecount', type: 'PIE', label: 'Serie Count', description: 'Количество игр в сериях' },
    { id: 'years', type: 'BAR', label: 'Years 90th - 20th', description: 'Количество игр по годам выпуска' },
    { id: 'languages', type: 'PIE', label: 'Languages', description: 'Распределение языков' },
    { id: 'mepurchasesbyyearinoriginalcurrency', type: 'BAR', label: 'Purchases by year', description: 'Стоимость покупок по годам в оригинальной валюте' },
    { id: 'mepurchasesbyyearinoriginUSD', type: 'BAR', label: 'Purchases by year in USD', description: 'Стоимость покупок по годам в USD' },
    { id: 'mecountpurchasesbyyear', type: 'BAR', label: 'Purchase count by year', description: 'Количество покупок по годам' },
  ];

  activeChart = this.charts.find(chart => chart.id === 'platforms')!;

  tableData: number[] = [];
  tableData2: number[] = [];
  tableLabels: string[] = [];

  private chart?: Chart;
  private ratingChart?: Chart;
  private yearChart?: Chart;

  private apiUrl = `${environment.apiUrl}/Diagram/diagram`;

  constructor(private http: HttpClient) {}

  getData(data: string): Observable<any> {
    return this.http.get<any>(this.apiUrl, {
      params: { diagram: data }
    });
  }

  ngOnInit(): void {
    this.buildChart(this.activeChart);
  }

  ngOnDestroy(): void {
    this.chart?.destroy();
    this.ratingChart?.destroy();
    this.yearChart?.destroy();
  }

  buildChart(diagram: Diagram): void {
    this.activeChart = diagram;

    this.chart?.destroy();

    this.getData(diagram.id).subscribe({
      next: response => {
        this.tableData = response.data ?? [];
        this.tableData2 = response.data2 ?? [];
        this.tableLabels = response.labels ?? [];

        this.createMainChart(diagram.type);
      },
      error: error => {
        console.error('Ошибка загрузки диаграммы:', error);
      }
    });
  }

  createMainChart(type: 'PIE' | 'BAR'): void {
    const canvas = document.getElementById('mainChart') as HTMLCanvasElement;

    if (!canvas) return;

    this.chart?.destroy();

    this.chart = new Chart(canvas, {
      type: type === 'PIE' ? 'doughnut' : 'bar',
      data: {
        labels: this.tableLabels,
        datasets: [
          {
            label: 'Games',
            data: this.tableData,
            backgroundColor: type === 'PIE'
              ? [
                  '#6366f1',
                  '#22c55e',
                  '#f59e0b',
                  '#ec4899',
                  '#06b6d4',
                  '#8b5cf6',
                  '#f97316',
                  '#14b8a6',
                  '#64748b',
                  '#e11d48'
                ]
              : 'rgba(99, 102, 241, 0.65)',
            borderColor: type === 'PIE' ? '#ffffff' : '#6366f1',
            borderWidth: 1,
            borderRadius: type === 'BAR' ? 6 : 0
          },
          ...(type === 'BAR' && this.tableData2.length
            ? [{
                label: 'Second dataset',
                data: this.tableData2,
                backgroundColor: 'rgba(34, 197, 94, 0.65)',
                borderColor: '#22c55e',
                borderWidth: 1,
                borderRadius: 6
              }]
            : [])
        ]
      },
      options: {
        responsive: true,
        maintainAspectRatio: false,
        plugins: {
          legend: {
            display: type === 'PIE'
          },
          title: {
            display: false
          }
        },
        ...(type === 'BAR'
          ? {
              scales: {
                y: {
                  beginAtZero: true
                }
              }
            }
          : {})
      }
    });
  }

  selectChart(diagram: Diagram): void {
    this.buildChart(diagram);
  }

  trackById(index: number, diagram: Diagram): string {
    return diagram.id;
  }

  get chartTotal(): number {
    return this.tableData.reduce((sum, value) => sum + value, 0);
  }
}
