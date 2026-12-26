// Render the three town map skins (SVG) to PNG at 1600 x 1150 with resvg.
import { readFileSync, writeFileSync } from 'node:fs';
import { Resvg } from '@resvg/resvg-js';

const maps = [
  ['raw/output/01-town-map-base.svg', 'raw/output/01-town-map-base.png'],
  ['raw/output/01-town-map-marrow-grid.svg', 'raw/output/01-town-map-marrow-grid.png'],
  ['raw/output/01-town-map-marrowhold.svg', 'raw/output/01-town-map-marrowhold.png'],
];

for (const [src, dst] of maps) {
  const svg = readFileSync(src, 'utf8');
  const resvg = new Resvg(svg, {
    fitTo: { mode: 'width', value: 1600 },
    font: {
      loadSystemFonts: false,
      defaultFontFamily: 'DejaVu Sans',
      fontFiles: [
        'node_modules/dejavu-fonts-ttf/ttf/DejaVuSans.ttf',
        'node_modules/dejavu-fonts-ttf/ttf/DejaVuSans-Bold.ttf',
        'node_modules/dejavu-fonts-ttf/ttf/DejaVuSans-Oblique.ttf',
      ],
    },
  });
  const png = resvg.render();
  writeFileSync(dst, png.asPng());
  console.log(`${dst} ${png.width}x${png.height}`);
}
