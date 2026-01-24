import { Injectable, NgZone } from '@angular/core';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class SseService {
  constructor(private zone: NgZone) {}

  connect(url: string): Observable<string> {
    return new Observable((observer) => {
      const source = new EventSource(url);

      source.onopen = () => {
        console.log('✅ SSE connected');
      };

      source.onmessage = (event) => {
        // 🔴 สำคัญมาก
        this.zone.run(() => {
          observer.next(event.data);
        });
      };

      source.onerror = (err) => {
        this.zone.run(() => observer.error(err));
        source.close();
      };

      return () => {
        source.close();
        console.log('❌ SSE closed');
      };
    });
  }
}
