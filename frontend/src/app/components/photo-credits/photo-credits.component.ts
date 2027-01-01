import { Component } from '@angular/core';

// Lisanslar fotoğrafçının adının ve lisansın gösterilmesini şart koşar.
const PHOTOS = [
  { car: 'Renault Clio', author: 'M 93', license: 'CC BY-SA 3.0 de', licenseUrl: 'https://creativecommons.org/licenses/by-sa/3.0/de/deed.en', source: 'https://commons.wikimedia.org/wiki/File:Renault_Clio_R.S._Line_(V)_%E2%80%93_f_17102021.jpg' },
  { car: 'Fiat Egea (Tipo)', author: 'Alexander Migl', license: 'CC BY-SA 4.0', licenseUrl: 'https://creativecommons.org/licenses/by-sa/4.0', source: 'https://commons.wikimedia.org/wiki/File:Fiat_Tipo_Sedan_Facelift_Leonberg_2022_1X7A0412.jpg' },
  { car: 'Peugeot 208', author: 'M 93', license: 'CC BY-SA 3.0 de', licenseUrl: 'https://creativecommons.org/licenses/by-sa/3.0/de/deed.en', source: 'https://commons.wikimedia.org/wiki/File:Peugeot_208_PureTech_130_EAT8_Allure_GT-Line_(II)_%E2%80%93_f_17102021.jpg' },
  { car: 'Hyundai i20', author: 'M 93', license: 'CC BY-SA 3.0 de', licenseUrl: 'https://creativecommons.org/licenses/by-sa/3.0/de/deed.en', source: 'https://commons.wikimedia.org/wiki/File:Hyundai_i20_1.0_T-GDI_Trend_(III,_Facelift)_%E2%80%93_f_09022025.jpg' },
  { car: 'Renault Megane', author: 'TuRbO_J', license: 'CC BY 2.0', licenseUrl: 'https://creativecommons.org/licenses/by/2.0', source: 'https://commons.wikimedia.org/wiki/File:2017_Renault_Megane_Intens_sedan_(Australia).jpg' },
  { car: 'Volkswagen Golf', author: 'M 93', license: 'CC BY-SA 3.0 de', licenseUrl: 'https://creativecommons.org/licenses/by-sa/3.0/de/deed.en', source: 'https://commons.wikimedia.org/wiki/File:VW_Golf_1.5_TSI_GOAL_(VIII,_Facelift)_%E2%80%93_f_31122024.jpg' },
  { car: 'Toyota Corolla', author: 'Mr.choppers', license: 'CC BY-SA 3.0', licenseUrl: 'https://creativecommons.org/licenses/by-sa/3.0', source: 'https://commons.wikimedia.org/wiki/File:2024_Toyota_Corolla_LE_in_Classic_Silver_Metallic,_front_right.jpg' },
  { car: 'Honda Civic', author: 'M 93', license: 'CC BY-SA 3.0 de', licenseUrl: 'https://creativecommons.org/licenses/by-sa/3.0/de/deed.en', source: 'https://commons.wikimedia.org/wiki/File:Honda_Civic_e-HEV_Sport_(XI)_%E2%80%93_f_30062024.jpg' },
  { car: 'Peugeot 3008', author: 'M 93', license: 'CC BY-SA 3.0 de', licenseUrl: 'https://creativecommons.org/licenses/by-sa/3.0/de/deed.en', source: 'https://commons.wikimedia.org/wiki/File:Peugeot_3008_Hybrid_136_e-DSC6_Allure_(III)_%E2%80%93_f_09022025.jpg' },
  { car: 'Toyota C-HR', author: 'TTTNIS', license: 'CC0', licenseUrl: 'https://creativecommons.org/publicdomain/zero/1.0/deed.en', source: 'https://commons.wikimedia.org/wiki/File:2019-2023_Toyota_C-HR_S-T.jpg' },
  { car: 'Volkswagen Tiguan', author: 'Vauxford', license: 'CC BY-SA 4.0', licenseUrl: 'https://creativecommons.org/licenses/by-sa/4.0', source: 'https://commons.wikimedia.org/wiki/File:2018_Volkswagen_Tiguan_R-Line_TSi_BlueMotion_4Motion_2.0_Front.jpg' },
  { car: 'Hyundai Tucson', author: 'M 93', license: 'CC BY-SA 3.0 de', licenseUrl: 'https://creativecommons.org/licenses/by-sa/3.0/de/deed.en', source: 'https://commons.wikimedia.org/wiki/File:Hyundai_Tucscon_1.6_T-GDI_Hybrid_Prime_(IV)_%E2%80%93_f_25042024.jpg' },
  { car: 'BMW 3 Serisi', author: 'Benespit', license: 'CC BY-SA 4.0', licenseUrl: 'https://creativecommons.org/licenses/by-sa/4.0', source: 'https://commons.wikimedia.org/wiki/File:0_BMW_G20_(2022)_1.jpg' },
  { car: 'BMW M4', author: 'LuvsMG481', license: 'CC BY-SA 4.0', licenseUrl: 'https://creativecommons.org/licenses/by-sa/4.0', source: 'https://commons.wikimedia.org/wiki/File:2021_BMW_M4_Competition_G82_front.jpg' },
  { car: 'Mercedes-AMG C 63', author: 'Autobilder Gratis', license: 'CC BY 2.0', licenseUrl: 'https://creativecommons.org/licenses/by/2.0', source: 'https://commons.wikimedia.org/wiki/File:Mercedes-AMG_C_63S_Photo_2020_Free_image_(49647520021).jpg' },
  { car: 'Tesla Model 3', author: 'M 93', license: 'CC BY-SA 3.0 de', licenseUrl: 'https://creativecommons.org/licenses/by-sa/3.0/de/deed.en', source: 'https://commons.wikimedia.org/wiki/File:Tesla_Model_3_Performance_(Facelift)_%E2%80%93_f_01012025.jpg' },
];

@Component({
  selector: 'app-photo-credits',
  template: `
    <div class="container section">
      <h1>Fotoğraf kaynakları</h1>
      <p>Örnek araçların fotoğrafları Wikimedia Commons'tan alındı, küçültüldü ve okunan plakalar kapatıldı. Kartlarda kenarları kırpılmış görünebilir.</p>
      <div class="table-responsive">
        <table class="table">
          <thead><tr><th>Araç</th><th>Fotoğrafçı</th><th>Lisans</th><th>Kaynak</th></tr></thead>
          <tbody>
            @for (photo of photos; track photo.car) {
              <tr>
                <td>{{ photo.car }}</td>
                <td>{{ photo.author }}</td>
                <td><a [href]="photo.licenseUrl">{{ photo.license }}</a></td>
                <td><a [href]="photo.source" [attr.aria-label]="photo.car + ' fotoğrafının kaynağı'">Wikimedia Commons</a></td>
              </tr>
            }
          </tbody>
        </table>
      </div>
    </div>
  `,
})
export class PhotoCreditsComponent {
  protected readonly photos = PHOTOS;
}
