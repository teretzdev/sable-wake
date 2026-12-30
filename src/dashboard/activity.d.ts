declare module 'virtual:sable-activity' {
  export interface Activity {
    source: 'commit' | 'decision' | 'chat' | 'session';
    date: string;
    title: string;
    detail: string;
    ref: string;
    tasks: string[];
  }

  const items: Activity[];
  export default items;
}
