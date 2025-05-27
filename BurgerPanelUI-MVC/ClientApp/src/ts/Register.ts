interface UserTypeElements {
    userTypeSelect: HTMLSelectElement;
    orgNameGroup: HTMLElement;
    publicIcon: HTMLElement;
    orgIcon: HTMLElement;
    orgNameInput: HTMLInputElement;
}

class RegistrationFormHandler {
    private elements: UserTypeElements;

    constructor() {
        this.elements = this.getElements();
        this.init();
    }

    private getElements(): UserTypeElements {
        return {
            userTypeSelect: document.getElementById('userTypeSelect') as HTMLSelectElement,
            orgNameGroup: document.getElementById('organizationNameGroup') as HTMLElement,
            publicIcon: document.getElementById('publicIcon') as HTMLElement,
            orgIcon: document.getElementById('orgIcon') as HTMLElement,
            orgNameInput: document.getElementById('Input_OrganizationName') as HTMLInputElement
        };
    }

    private init(): void {
        this.elements.userTypeSelect.addEventListener('change', (event: Event) => {
            this.handleUserTypeChange(event);
        });

        document.addEventListener('DOMContentLoaded', () => {
            this.showValidationSummaryIfNeeded();
        });
    }

    private handleUserTypeChange(event: Event): void {
        const target = event.target as HTMLSelectElement;
        const selectedValue: string = target.value;

        this.resetIconStates();

        switch (selectedValue) {
            case 'Organization':
                this.showOrganizationFields();
                this.highlightOrgIcon();
                break;
            case 'Public':
                this.hideOrganizationFields();
                this.highlightPublicIcon();
                break;
            default:
                this.hideOrganizationFields();
                break;
        }
    }

    private resetIconStates(): void {
        this.elements.publicIcon.className = 'text-muted';
        this.elements.orgIcon.className = 'text-muted';
    }

    private showOrganizationFields(): void {
        this.elements.orgNameGroup.classList.remove('d-none');
        this.elements.orgNameGroup.classList.add('d-block');
        this.elements.orgNameInput.required = true;
    }

    private hideOrganizationFields(): void {
        this.elements.orgNameGroup.classList.add('d-none');
        this.elements.orgNameGroup.classList.remove('d-block');
        this.elements.orgNameInput.required = false;
    }

    private highlightOrgIcon(): void {
        this.elements.orgIcon.className = 'text-primary';
    }

    private highlightPublicIcon(): void {
        this.elements.publicIcon.className = 'text-primary';
    }

    private showValidationSummaryIfNeeded(): void {
        const validationSummary: HTMLElement | null =
            document.querySelector('[asp-validation-summary="ModelOnly"]');

        if (validationSummary && validationSummary.innerHTML.trim()) {
            validationSummary.classList.remove('d-none');
        }
    }
}

new RegistrationFormHandler();