import { CoursefeedbackTemplatePage } from './app.po';

describe('Coursefeedback App', function () {
    let page: CoursefeedbackTemplatePage;

    beforeEach(() => {
        page = new CoursefeedbackTemplatePage();
    });

    it('should display message saying app works', () => {
        page.navigateTo();
        expect(page.getParagraphText()).toEqual('app works!');
    });
});
