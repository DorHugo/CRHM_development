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
                RekruteringQuestionGroup: resolve(__dirname, 'src/ts/Entrypoints/Recruitment/Recruitment'),
                MyPanel: resolve(__dirname, 'src/ts/Entrypoints/MyPanels'),
                Loting: resolve(__dirname, 'src/ts/Entrypoints/Recruitment/Loting.ts'),
                Codes: resolve(__dirname, 'src/ts/Entrypoints/Recruitment/Codes.ts'),
                Facilitation: resolve(__dirname, 'src/ts/PanelManagement/Facilitation.ts'),
                Verslag: resolve(__dirname, 'src/ts/Entrypoints/InformationProject/Verslag.ts'),
                Dashboard: resolve(__dirname, 'src/ts/Organization/Dashboard.ts'),
                ProjectPagina: resolve(__dirname, 'src/ts/Entrypoints/InformationProject/ProjectPagina.ts'),
                Enquete: resolve(__dirname, 'src/ts/Entrypoints/Reflection/Enquete.ts'),
                PanelLid: resolve(__dirname, 'src/ts/PanelLid.ts'),
                Navbar: resolve(__dirname, 'src/ts/Organization/Navbar.ts'),
                Recommendation: resolve(__dirname, 'src/ts/PanelManagement/Recommendation.ts'),
                Results: resolve(__dirname, 'src/ts/PanelManagement/Results.ts'),
                PanelDashboard: resolve(__dirname, 'src/scss/PanelDashboard.scss'),
                MyPanels: resolve(__dirname, 'src/scss/MyPanels.scss'),
                QuestionnaireScss: resolve(__dirname, 'src/scss/Questionnaire.scss'),
                ResultPage: resolve(__dirname, 'src/scss/ResultPage.scss'),
                Rekrutingscss: resolve(__dirname, 'src/scss/Rekruting.scss'),
                CodesScss: resolve(__dirname, 'src/scss/Codes.scss'),
                HomePaginaScss: resolve(__dirname, 'src/scss/HomePagina.scss'),
                SaveTekst: resolve(__dirname, 'src/ts/Entrypoints/Admin/SaveTekst.ts'),
                PhaseScss: resolve(__dirname, 'src/scss/Phase.scss'),
                Questionaire: resolve(__dirname, 'src/ts/Entrypoints/Admin/Questionnaire.ts'),
                TimeLineScss: resolve(__dirname, 'src/scss/TimeLine.scss'),
                TimeLine: resolve(__dirname, 'src/ts/Entrypoints/InformationProject/TimeLine.ts'),
                DashboardPanels: resolve(__dirname, 'src/ts/Entrypoints/Dashboard.ts'),
                ResultTs: resolve(__dirname, 'src/ts/Entrypoints/Facilitations/Results.ts'),
                ProjectPaginaScss: resolve(__dirname, 'src/scss/ProjectPagina.scss'),
                AnnouncementsScss: resolve(__dirname, 'src/scss/Announcements.scss'),
                PanelLidScss: resolve(__dirname, 'src/scss/PanelLidDashboard.scss'),
                Announcements: resolve(__dirname, 'src/ts/Entrypoints/InformationProject/Announcement.ts'),
                Register: resolve(__dirname, 'src/ts/Register.ts'),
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