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
                RekruteringIndex: resolve(__dirname, 'src/ts/Organization/Index.ts'),
                RekruteringQuestionGroup:resolve(__dirname, 'src/ts/Organization/QuestionGroup.ts'),
                LoginWithCode:resolve(__dirname, 'src/ts/SignUp/LoginWithCode.ts'),
                SignUpPanelLid:resolve(__dirname, 'src/ts/SignUp/SignUpPanelLid.ts'),
                Loting:resolve(__dirname, 'src/ts/Entrypoints/Recruitment/Loting.ts'),
                Codes:resolve(__dirname, 'src/ts/Organization/Codes.ts'),
                Facilitation:resolve(__dirname, 'src/ts/PanelManagement/Facilitation.ts'),
                Verslag:resolve(__dirname, 'src/ts/PanelManagement/Verslag.ts'),
                Dashboard:resolve(__dirname, 'src/ts/Organization/Dashboard.ts'),
                ProjectPagina:resolve(__dirname, 'src/ts/Organization/ProjectPagina.ts'),
                Enquete:resolve(__dirname, 'src/ts/Organization/Enquete.ts'),
                EnquetePanelLid:resolve(__dirname, 'src/ts/PanelLid.ts'),
                Navbar:resolve(__dirname, 'src/ts/Organization/Navbar.ts'),
                Recommendation:resolve(__dirname, 'src/ts/PanelManagement/Recommendation.ts'),
                QuestionnaireScss:resolve(__dirname, 'src/scss/Questionnaire.scss'),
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
