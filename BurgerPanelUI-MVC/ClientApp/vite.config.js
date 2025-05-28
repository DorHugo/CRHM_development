import {dirname, resolve} from 'path';
import {defineConfig} from 'vite';
import {fileURLToPath} from 'url';

const __filename = fileURLToPath(import.meta.url);
const __dirname = dirname(__filename);

export default defineConfig({
    base: '/dist/',
    build: {
        sourcemap: true,
        outDir: resolve(__dirname, '..', 'wwwroot', 'dist'),
        emptyOutDir: true,
        rollupOptions: {
            input: {
                index: resolve(__dirname, 'src/ts/index.ts'),
                site: resolve(__dirname, 'src/ts/site.ts'),
                validation: resolve(__dirname, 'src/ts/validation.ts'),
                PanelLid: resolve(__dirname, 'src/ts/PanelLid.ts'),
                Register: resolve(__dirname, 'src/ts/Register.ts'),
                MyPanel: resolve(__dirname, 'src/ts/Entrypoints/MyPanels'),
                DashboardPanels: resolve(__dirname, 'src/ts/Entrypoints/Dashboard.ts'),
                //Rekruitment Entrypoints
                RekruteringQuestionGroup: resolve(__dirname, 'src/ts/Entrypoints/Recruitment/Recruitment'),
                Loting: resolve(__dirname, 'src/ts/Entrypoints/Recruitment/Loting.ts'),
                Codes: resolve(__dirname, 'src/ts/Entrypoints/Recruitment/Codes.ts'),
                //InformaionProject Entrypoints
                Verslag: resolve(__dirname, 'src/ts/Entrypoints/InformationProject/Verslag.ts'),
                ProjectPagina: resolve(__dirname, 'src/ts/Entrypoints/InformationProject/ProjectPagina.ts'),
                Announcements: resolve(__dirname, 'src/ts/Entrypoints/InformationProject/Announcement.ts'),
                TimeLine: resolve(__dirname, 'src/ts/Entrypoints/InformationProject/TimeLine.ts'),
                //facilitation Entrypoints
                Facilitation: resolve(__dirname, 'src/ts/Entrypoints/Facilitations/Facilitation.ts'),
                ResultTs: resolve(__dirname, 'src/ts/Entrypoints/Facilitations/Results.ts'),
                Recommendation: resolve(__dirname, 'src/ts//Entrypoints/Facilitations/Recommendation.ts'),

                //organization Entrypoints
                Dashboard: resolve(__dirname, 'src/ts/Organization/Dashboard.ts'),
                Navbar: resolve(__dirname, 'src/ts/Organization/Navbar.ts'),
                //reflection Entrypoints
                Enquete: resolve(__dirname, 'src/ts/Entrypoints/Reflection/Enquete.ts'),
        
                //admin Entrypoints
                SaveTekst: resolve(__dirname, 'src/ts/Entrypoints/Admin/SaveTekst.ts'),
                Questionaire: resolve(__dirname, 'src/ts/Entrypoints/Admin/Questionnaire.ts'),

                Results: resolve(__dirname, 'src/ts/PanelManagement/Results.ts'),
            },
            output: {
                entryFileNames: '[name].entry.js',
                assetFileNames: (assetInfo) => {
                    if (assetInfo.name.endsWith('.css')) {
                        return '[name].css';
                    }
                    return '[name].[ext]';
                }
            }
        }
    },
    resolve: {
        extensions: ['.ts', '.js']
    },
    css: {
        preprocessorOptions: {
            scss: {
                // scss options if needed
            }
        }
    },
});