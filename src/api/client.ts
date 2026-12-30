import type { DemoScenarioSummary, OrderView } from '@/domain/types';

interface ProblemDetails {
  title?: string;
  detail?: string;
  errors?: Record<string, string[]>;
}

export class ApiError extends Error {
  constructor(
    public readonly status: number,
    public readonly title: string,
    public readonly detail: string,
  ) {
    super(detail || title || `HTTP ${status}`);
    this.name = 'ApiError';
  }
}

export type ApiErrorReason = 'network' | 'notFound' | 'access' | 'conflict' | 'generic';

export function apiErrorReason(error: unknown): ApiErrorReason {
  if (!(error instanceof ApiError)) return 'generic';
  if (error.status === 0) return 'network';
  if (error.status === 404) return 'notFound';
  if (error.status === 401 || error.status === 403) return 'access';
  if (error.status === 409) return 'conflict';
  return 'generic';
}

async function request<T>(path: string, init: RequestInit = {}): Promise<T> {
  let response: Response;
  try {
    response = await fetch(path, {
      ...init,
      headers: {
        Accept: 'application/json',
        ...(init.headers ?? {}),
      },
    });
  } catch {
    throw new ApiError(0, 'Network error', 'Could not reach the API.');
  }

  if (!response.ok) {
    let problem: ProblemDetails = {};
    try {
      problem = (await response.json()) as ProblemDetails;
    } catch {
      // Non-JSON error response (proxy/nginx error page).
    }

    const validationError = problem.errors
      ? Object.values(problem.errors).flat()[0]
      : undefined;
    const detail =
      validationError ?? problem.detail ?? problem.title ?? `Request failed with HTTP ${response.status}.`;
    throw new ApiError(response.status, problem.title ?? '', detail);
  }

  if (response.status === 204) {
    return undefined as T;
  }

  return (await response.json()) as T;
}

function orderHeaders(token?: string): Record<string, string> {
  return token ? { 'X-Order-Token': token } : {};
}

export function createIdempotencyKey(action: string): string {
  const randomPart =
    typeof globalThis.crypto?.randomUUID === 'function'
      ? globalThis.crypto.randomUUID()
      : `${Date.now()}-${Math.random().toString(36).slice(2)}`;
  return `${action}-${randomPart}`;
}

export function getOrder(publicId: string, token?: string): Promise<OrderView> {
  return request<OrderView>(`/api/orders/${encodeURIComponent(publicId)}`, {
    headers: orderHeaders(token),
  });
}

function orderAction(
  publicId: string,
  action: 'confirm' | 'pay',
  token?: string,
): Promise<OrderView> {
  return request<OrderView>(`/api/orders/${encodeURIComponent(publicId)}/${action}`, {
    method: 'POST',
    headers: {
      ...orderHeaders(token),
      'Idempotency-Key': createIdempotencyKey(action),
    },
  });
}

export function confirmOrder(publicId: string, token?: string): Promise<OrderView> {
  return orderAction(publicId, 'confirm', token);
}

export function payOrder(publicId: string, token?: string): Promise<OrderView> {
  return orderAction(publicId, 'pay', token);
}

export function getDemoScenarios(): Promise<DemoScenarioSummary[]> {
  return request<DemoScenarioSummary[]>('/api/demo/scenarios');
}

export function resetDemo(): Promise<DemoScenarioSummary[]> {
  return request<DemoScenarioSummary[]>('/api/demo/reset', { method: 'POST' });
}
