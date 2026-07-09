interface Props {
  parentElement: HTMLElement;
  settings: {
    message?: string;
    button?: string;
    action?: Function;
  };
  height?: number;
  border?: boolean;
}

export declare class EmptyState {
  constructor(props: Props);

  init(): void;

  destroy(): void;

  render(): void;

  private removeEventListeners(): void;

  private addEventListeners(): void;
}

