import { Validators } from '@angular/forms';
export const username = Validators.pattern(/^[a-zA-Z0-9._-]{3,64}$/);
