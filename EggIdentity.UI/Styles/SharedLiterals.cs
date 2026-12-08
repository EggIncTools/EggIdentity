namespace EggIdentity.Styles;

public static class SharedLiterals {
    public const string Tail = """
        @keyframes pulse {
          50% {
            opacity: .5;
          }
        }
        @keyframes pane-in {
          from {
            opacity: 0;
            transform: translateX(var(--pane-shift,-0.75rem));
          }
        }
        @keyframes pane-in-reverse {
          from {
            opacity: 0;
            transform: translateX(calc(-1 * var(--pane-shift,-0.75rem)));
          }
        }
        @keyframes scroll-marker {
          to {
            top: calc(100% - var(--scroll-marker-h,12%));
          }
        }
        @supports not (animation-timeline: scroll()) {
          .scroll-marker {
            animation: none;
          }
        }
        body:has(.modal-backdrop) {
          overflow: hidden;
        }
        @position-try --tt-top-right {
          position-area: top span-right;
          justify-self: start;
          margin: 0 0 10px;
        }
        @position-try --tt-top-left {
          position-area: top span-left;
          justify-self: end;
          margin: 0 0 10px;
        }
        @position-try --tt-bottom-right {
          position-area: bottom span-right;
          justify-self: start;
          margin: 10px 0 0;
        }
        @position-try --tt-bottom-left {
          position-area: bottom span-left;
          justify-self: end;
          margin: 10px 0 0;
        }
        @container anchored(fallback: flip-block) or anchored(fallback: --tt-bottom-right) or anchored(fallback: --tt-bottom-left) {
          .tooltip-floating.tooltip-fixed::before, .tooltip-floating.tooltip-fixed::after {
            top: auto;
            bottom: 100%;
            border-top-color: transparent;
          }
          .tooltip-floating.tooltip-fixed::before {
            border-bottom-color: var(--tooltip-border,var(--color-border));
          }
          .tooltip-floating.tooltip-fixed::after {
            border-bottom-color: var(--tooltip-bg,rgba(33,37,41,.95));
          }
        }
        @container anchored(fallback: --tt-top-right) or anchored(fallback: --tt-bottom-right) {
          .tooltip-floating.tooltip-fixed::before, .tooltip-floating.tooltip-fixed::after {
            left: 16px;
          }
        }
        @container anchored(fallback: --tt-top-left) or anchored(fallback: --tt-bottom-left) {
          .tooltip-floating.tooltip-fixed::before, .tooltip-floating.tooltip-fixed::after {
            left: calc(100% - 16px);
          }
        }
        @supports (anchor-name: --m) {
          .menu-wrap {
            anchor-name: --menu;
            anchor-scope: --menu;
          }
          .menu, .menu.open {
            position: fixed;
            position-anchor: --menu;
            position-area: bottom span-left;
            position-try-fallbacks: flip-block;
            inset: auto;
            margin: 6px 0 0;
          }
          .menu.menu-start {
            position-area: bottom span-right;
          }
        }
        @supports (anchor-name: --tt) and (not (container-type: anchored)) {
          .tooltip-floating.tooltip-fixed::before, .tooltip-floating.tooltip-fixed::after {
            display: none;
          }
        }
        @supports not (anchor-name: --tt) {
          .tooltip-trigger, .tooltip-point {
            position: relative;
          }
          .tooltip-point {
            position: absolute;
          }
          .tooltip-floating.tooltip-fixed {
            position: absolute;
            left: 50%;
            bottom: 100%;
            top: auto;
            margin: 0;
            transform: translateX(calc(-50% + var(--tt-shift-x,0px))) translateY(-10px) scale(var(--tt-scale,1));
          }
        }
        @media (max-width: 44rem) {
          .suite-switcher.suite-bar {
            flex-wrap: wrap;
            gap: 0;
            padding: 0;
          }
          .suite-bar .suite-wordmark {
            order: 1;
            padding: var(--suite-wordmark-padding-narrow,0.5rem 0.6rem);
          }
          .suite-account.suite-bar {
            order: 2;
            margin-left: auto;
            padding: var(--suite-account-padding-narrow,0 1.1rem 0 0.5rem);
          }
          .suite-bar .suite-tools-nav {
            order: 3;
            flex-basis: 100%;
          }
          .suite-bar .suite-tools {
            flex: 1;
            justify-content: space-evenly;
            border-inline: 0;
            border-top: var(--suite-tools-border,1px solid var(--color-border));
          }
          .suite-bar .suite-tool-item {
            flex: 1;
          }
          .suite-bar .suite-tool {
            flex: 1;
            padding: var(--suite-tool-padding-narrow,0.45rem 0.4rem);
            font-size: var(--suite-tool-size-narrow,0.85em);
          }
          .suite-bar .suite-tool.suite-tool-soon {
            margin-left: 0;
            flex: 0 0 auto;
            padding: var(--suite-soon-padding-narrow,0.45rem 0.6rem);
          }
          .suite-bar .suite-tool-soon .suite-tool-name {
            display: none;
          }
        }
        @media (max-width: 47.9375rem) {
          .report-grid {
            grid-template-columns: minmax(0,1fr);
            grid-auto-rows: auto;
          }
          .report-grid-cell {
            grid-column: auto;
            grid-row: auto;
            height: var(--report-grid-cell-narrow,20rem);
          }
          .tooltip-trigger, .tooltip-point {
            position: relative;
          }
          .tooltip-point {
            position: absolute;
          }
          .tooltip-floating.tooltip-fixed {
            position: absolute;
            position-anchor: auto;
            position-area: none;
            position-try-fallbacks: none;
            container-type: normal;
            justify-self: auto;
            left: 50%;
            bottom: 100%;
            top: auto;
            margin: 0;
            transform: translateX(calc(-50% + var(--tt-shift-x,0px))) translateY(-10px) scale(var(--tt-scale,1));
          }
          .consent-banner {
            bottom: 0;
            left: 0;
            width: 100%;
            transform: none;
            border-radius: var(--suite-consent-radius-narrow,0);
            flex-direction: row;
            flex-wrap: wrap;
            align-items: center;
            padding: var(--suite-consent-padding-narrow,calc(var(--spacing)*2) calc(var(--spacing)*3));
          }
          .consent-banner .consent-text {
            flex: 1 1 12rem;
            min-width: 0;
          }
          .consent-banner .consent-options {
            flex-basis: 100%;
          }
          .consent-banner .consent-actions {
            flex: 0 1 auto;
          }
        }
        @media (min-width: 48rem) and (max-width: 73.75rem) {
          .report-grid {
            grid-template-columns: repeat(var(--report-grid-cols-mid,4),minmax(0,1fr));
            grid-auto-rows: var(--report-grid-row-mid,max(5rem,calc((100cqi - (var(--report-grid-cols-mid,4) - 1) * var(--report-grid-gap,0.75rem)) / var(--report-grid-cols-mid,4))));
          }
          .report-grid-cell {
            grid-column: auto / span min(var(--rg-w,1),var(--report-grid-cols-mid,4));
            grid-row: auto / span var(--rg-h,1);
          }
        }
        :where(.diagram-edge) {
          fill: none;
          stroke: var(--diagram-edge,var(--color-border));
          stroke-linecap: round;
        }
        :where(.diagram-edge-back) {
          stroke-dasharray: var(--diagram-edge-back-dash,4 3);
        }
        .diagram-fit {
          container-type: inline-size;
          overflow: hidden;
        }
        .diagram-fit .diagram-stage {
          --diagram-scale: min(1, tan(atan2(100cqw, var(--diagram-w))));
          width: calc(var(--diagram-w) * var(--diagram-scale));
          height: calc(var(--diagram-h) * var(--diagram-scale));
        }
        .diagram-fit .diagram-canvas {
          transform: scale(var(--diagram-scale));
        }
        @container (max-width: 48rem) {
          .view-tab-sub {
            white-space: nowrap;
            overflow: hidden;
            text-overflow: ellipsis;
          }
        }
        @container (max-width: 30rem) {
          .view-tab-sub {
            display: none;
          }
        }
        @container (max-width: 20rem) {
          .suite-rail .suite-tool-soon .suite-tool-name {
            display: none;
          }
        }
        @container (max-width: 34rem) {
          .filter-builder-row {
            flex-wrap: wrap;
          }
          .filter-builder-field, .filter-builder-op {
            flex: 1 1 calc(50% - 0.5rem);
          }
          .filter-builder-value {
            flex-basis: 100%;
          }
        }
        @media (prefers-reduced-motion: reduce) {
          .filter-builder-select, .filter-builder-btn,
          .modal-card, .modal-card.wb-card, .wb-rail, .wb-main, .wb-drawer, .wb-drawer.wb-drawer-open, .wb-drawer-tab, .tooltip-floating, .popover, .toast, .cal-period, .cal-row, .suite-tool, .fab-bubble, .progress-fill, .caret, .mask, .menu, .menu.open, .drop-zone,
          .report-mark, .report-dim, .report-heat-cell, .report-builder-add, .report-builder-remove, .report-color-swatch, .report-card, .report-grid-cell,
          .diagram-tool, .diagram-node, .diagram-node-toggle,
          .segmented-opt, .view-tab,
          .canvas-palette-item, .canvas-item {
            transition: none;
          }
          .pulse, .pane-in, .pane-in-reverse, .wb-pane-in {
            animation: none;
          }
          .scroll-marker {
            animation-timing-function: step-end;
          }
        }
        """;
}
