import {
  Component,
  AfterViewInit,
  ElementRef,
  ViewChild
} from '@angular/core';

import { geoMercator, geoPath } from 'd3-geo';
import { feature } from 'topojson-client';
import world from '@cublya/world-atlas/countries-50m.json';

import type { Geometry } from 'geojson';
import type { FeatureCollection } from 'geojson';


interface Country {
  id: string;
  properties: {
    name: string;
  };
  geometry: Geometry;
}

@Component({
  selector: 'app-world-map',
  standalone: false,
  templateUrl: './world-map.component.html',
  styleUrl: './world-map.component.css',
})
export class WorldMapComponent implements AfterViewInit {

  @ViewChild('map') map!: ElementRef<SVGSVGElement>;

  selectedCountry: Country | null = null;
  selectedCountryDataId: string | null = null;

  countryData: Record<string, {
    number: number;
    color: string;
    info: string;
  }> = {
    '752': {
      number: 42,
      color: '#2563eb',
      info: 'Sweden'
    },
    '578': {
      number: 37,
      color: '#dc2626',
      info: 'Norway'
    },
    '246': {
      number: 25,
      color: '#16a34a',
      info: 'Finland'
    },
    '208': {
      number: 50,
      color: '#e409f4',
      info: 'Denmark'
    },
    '804': {
      number: 51,
      color: '#fff700',
      info: 'Ukraine'
    },
    '826': {
      number: 51,
      color: '#fd5500',
      info: 'United Kingdom'
    },
    '250': {
      number: 52,
      color: '#01d8e8',
      info: 'France'
    }
  };

  ngAfterViewInit() {
    this.drawMap();
  }

  drawMap() {
    const width = 1000;
    const height = 550;

    const projection = geoMercator()
      .scale(150)
      .translate([width / 2, height / 1.5]);

    const path = geoPath(projection);

    const countries = (
      feature(
        world as any,
        (world as any).objects.countries
      ) as unknown as FeatureCollection
    ).features as unknown as Country[];

    countries.forEach(country => {
  console.log(country.id, country.properties.name);
});

    const svg = this.map.nativeElement;
    const countryGroups = new Map<string, SVGPathElement[]>();

    countries.forEach(country => {

      // Greenland uses Denmark's data
      const countryId = country.id === '304'
        ? '208'
        : country.id;

      const data = this.countryData[countryId];

      const element = document.createElementNS(
        'http://www.w3.org/2000/svg',
        'path'
      );

      const groupId = countryId === '208' ? '208' : countryId;

      if (!countryGroups.has(groupId)) {
        countryGroups.set(groupId, []);
      }

      countryGroups.get(groupId)!.push(element);

      element.setAttribute('d', path(country as any) || '');
      element.setAttribute('fill', data?.color || '#d1d5db');
      element.setAttribute('stroke', '#ffffff');
      element.setAttribute('stroke-width', '0.5');

      element.style.cursor = 'pointer';

      // Click
      element.addEventListener('click', () => {
        this.selectedCountry = countryId === '208'
          ? countries.find(c => String(c.id) === '208') ?? country
          : country;

        this.selectedCountryDataId = countryId;
      });

      element.addEventListener('mouseenter', () => {
        countryGroups.get(groupId)!.forEach(el => {
          el.setAttribute('opacity', '0.6');
        });
      });

      element.addEventListener('mouseleave', () => {
        countryGroups.get(groupId)!.forEach(el => {
          el.setAttribute('opacity', '1');
        });
      });

      svg.appendChild(element);
    });
  }
}
