export default {
  meta: {
    showcaseTitle: 'Gector Sale — buyer cabinet',
    orderTitle: 'Order # {number} — Gector Sale',
  },
  brand: {
    name: 'Gector Sale',
    cabinet: 'Buyer cabinet',
  },
  common: {
    skipToContent: 'Skip to content',
    language: 'Interface language',
    toScenarios: 'All scenarios',
    back: 'Back',
    openScenario: 'Open scenario',
    openCabinet: 'Open cabinet',
    training: 'Training data',
    trainingDoc: 'Training document',
    notForPayment: 'Not for real payments',
    demo: 'Demo',
    current: 'Now',
    awaitingPayment: 'Awaiting payment',
    loading: 'Loading data…',
    retry: 'Retry',
  },
  errors: {
    loadTitle: 'Could not load data',
    network: 'The server is unavailable. Check your connection and try again.',
    notFound: 'Order not found. Check the link or reset the demo scenarios.',
    access: 'Access to this order is denied. A closed order requires an access token.',
    conflict: 'The order state has already changed. Reload the page and try again.',
    generic: 'Something went wrong. Please try again.',
  },
  statuses: {
    received: 'Order received',
    matching: 'Matching items',
    offer: 'Offer ready',
    shipment: 'Sent for shipment',
    shipped: 'Shipped',
  },
  payments: {
    not_issued: 'Invoice not issued',
    unpaid: 'Unpaid',
    paid: 'Paid (training)',
  },
  showcase: {
    eyebrow: 'Buyer cabinet prototype · order # {number}',
    title: 'Order, status and invoice on one clear page',
    lead: 'We show the buyer what is happening with their request: which items are already matched, how much they cost, what is still pending and what to do next.',
    preview: {
      statusLabel: 'Current status',
      status: 'Matching items',
      progress: '{matched} of {total} items matched',
      totalLabel: 'Total for matched items',
      invoice: 'Invoice {number} · {count} items',
      invoiceNone: 'Invoice not issued yet',
      disclaimer: 'Training data · not for real payments',
    },
    scenariosTitle: 'Processing scenarios',
    scenariosLead:
      'Six states of the prototype, from order receipt to shipment. Confirmation and training payment are saved on the server, and the reset button returns all scenarios to their initial states.',
    live: 'Live API and PostgreSQL data · demo is open without sign-in',
    reset: 'Reset demo',
    resetting: 'Resetting…',
    resetDone: 'Demo reset complete',
    resetHint:
      'Reset restores all six demo orders to their initial states and removes demo payments and idempotency records.',
    loadingHint: 'Fetching scenarios from the API…',
    actionRequired: 'Action required',
    noAction: 'No buyer action needed',
    positionsCount: 'Items: {matched} of {total}',
    scenarioNo: 'Scenario {n}',
    howTitle: 'Processing and payment are separate',
    howLead:
      'The processing status shows the stage the order is at. Payment is shown separately: an invoice can already be issued while the last item is still being matched.',
    howProcessingTitle: 'Order processing',
    howPaymentTitle: 'Payment',
    howPayment1: 'Invoice not issued — the order has not been priced yet',
    howPayment2: 'Invoice issued, unpaid',
    howPayment3: 'Paid (training) — the order is sent for shipment',
  },
  scenarios: {
    received: {
      name: 'Order received',
      summary:
        '0 of 10 items. The order is accepted, matching has not started yet. No invoice, no action required.',
      action: 'No action required',
    },
    matching: {
      name: 'Matching items',
      summary:
        '9 of 10 items are matched, total 131,786 ₽. One item is pending, the invoice for matched items is available.',
      action: 'No action required',
    },
    offer: {
      name: 'Offer ready',
      summary:
        'All 10 items are matched, total 136,366 ₽. Review the offer and confirm it.',
      action: 'Confirmation required',
    },
    confirmed: {
      name: 'Awaiting payment',
      summary:
        'The buyer has confirmed the offer. Pay the invoice and the order will be sent for shipment.',
      action: 'Payment required',
    },
    shipment: {
      name: 'Sent for shipment',
      summary:
        'The invoice is paid (training). The order is being assembled and sent for shipment, no action required.',
      action: 'No action required',
    },
    shipped: {
      name: 'Shipped',
      summary: 'The order has been shipped and completed. The invoice is paid (training).',
      action: 'No action required',
    },
  },
  order: {
    eyebrow: 'Order # {number}',
    demoScenario: 'Demo scenario: {name}',
    changeScenario: 'Change scenario',
    loadingHint: 'Loading the order state from the API…',
    paymentLabel: 'Invoice payment',
    hero: {
      received: {
        title: 'Order received',
        lead: 'Order # {number} has been accepted for processing. We will start matching items from suppliers soon — nothing is required from you yet.',
      },
      matching: {
        title: 'Matching items',
        lead: '9 of 10 items are already matched from suppliers. One item is still being matched — no action is required from you yet.',
      },
      offer: {
        title: 'Offer ready',
        lead: 'All 10 items are matched and the invoice is ready. Review the items, shipping dates and totals, then confirm the offer.',
      },
      confirmed: {
        title: 'Offer ready',
        lead: 'You have confirmed the offer. The last step is to pay the invoice — after that we will send the order for shipment.',
      },
      shipment: {
        title: 'Sent for shipment',
        lead: 'Payment received. The order is being assembled and sent for shipment — no action is required from you.',
      },
      shipped: {
        title: 'Shipped',
        lead: 'The order has been shipped and completed. Thank you for choosing Gector Sale.',
      },
    },
    stepper: {
      label: 'Order processing stages',
    },
    action: {
      confirm: {
        eyebrow: 'Action required',
        title: 'Confirm the offer',
        text: 'Review the items, shipping dates and total. Payment becomes available after confirmation.',
        button: 'Confirm offer',
        note: 'Payment becomes available after confirmation.',
      },
      pay: {
        eyebrow: 'Payment is the last step',
        title: 'Pay the invoice to send the order for shipment',
        text: 'The offer is confirmed. Payment is for training only — no real money is charged; the server records the payment and sends the order for shipment.',
        button: 'Pay invoice (training)',
        note: 'Training payment: the state is saved on the server in the demo database and can be restored with “Reset demo”.',
      },
      processing: 'Processing…',
      none: {
        title: 'No action is required from you',
        received: 'We will start matching items shortly and show the result on this page.',
        matching:
          'We are still matching the last item. As soon as it appears, you will be able to confirm the offer here.',
        shipment: 'The order is being assembled and sent for shipment. Payment has been received (training).',
        shipped: 'The order is complete. Documents remain available for download.',
      },
    },
    items: {
      title: 'Order items',
      subtitle: 'Match each original request item with the product selected from a supplier.',
      namesNote:
        'Product names are shown in Russian as they appear in the original request and the supplier catalogue.',
      counter: '{matched} of {total} matched',
      yourRequest: 'Your request',
      supplierOffer: 'Supplier offer',
      matched: 'Matched',
      pendingChip: 'Matching',
      pendingTitle: 'Item is awaiting matching',
      pendingText:
        'A manager is looking for this product from suppliers. Price and lead time will appear after matching — the item is not included in the total yet.',
      pendingPrice: '—',
      pendingEta: 'To be confirmed',
      sku: 'SKU {sku}',
      qtyLabel: 'Quantity',
      priceLabel: 'Unit price',
      sumLabel: 'Line total',
      etaLabel: 'Shipping',
      itemAria: 'Item {id}: {name}',
    },
    summary: {
      title: 'Order summary',
      totalScoped: 'Total for priced items',
      totalAll: 'Total for {count} items',
      totalScopedCount: 'Total for {matched} of {total} items',
      totalEmpty: 'Total not calculated yet',
      progress: '{matched} of {total} items matched',
      breakdown: '{matched} priced · {pending} pending',
      breakdownAll: 'All {total} items are priced',
      pendingNote:
        'Item {ids} is awaiting matching and is not included in the total yet. The total may change once it is matched.',
      pendingNotePlural:
        'Items {ids} are awaiting matching and are not included in the total yet. The total may change once they are matched.',
      allMatchedNote: 'All items are priced — the total is fixed in the invoice.',
      emptyNote: 'No items are matched yet. The total will appear after the first supplier offers.',
      progressAria: '{matched} of {total} items matched',
      invoiceTitle: 'Invoice # {number}',
      invoicePartial: 'The invoice covers {count} matched items. Item {pending} is not included.',
      invoiceFull: 'The invoice covers all {count} items.',
      invoicePaidNote: 'Invoice paid (training).',
      invoiceUnpaidNote: 'Invoice issued, awaiting payment.',
      invoiceNoneTitle: 'Invoice not issued yet',
      invoiceNoneText: 'The invoice will appear once items are matched.',
      download: 'Download invoice PDF',
      downloadHint: 'PDF · 1 page',
      trainingWarning:
        'Training document. Details are fictional; the invoice is not intended for payment.',
    },
    buyer: {
      title: 'Buyer and payer',
      subtitle: 'Details from the training order. The buyer and the payer are the same entity.',
      name: 'Company',
      inn: 'Tax ID (INN)',
      kpp: 'Reason code (KPP)',
      address: 'Address',
      email: 'Email',
      note: 'Fictional training details. Not for real payments.',
    },
    footer: {
      disclaimer:
        'Gector Sale training buyer cabinet. All details and documents are fictional; the invoice is not intended for real payment. Demo data is stored in PostgreSQL and can be reset from the showcase.',
    },
  },
  eta: {
    days23: '2–3 business days after payment',
    days57: '5–7 business days after payment',
    days35: '3–5 business days after payment',
    unknown: 'To be confirmed',
  },
  units: {
    pcs: 'pcs',
  },
  footer: {
    left: '© {year} Gector Sale · Buyer cabinet prototype',
    right: 'Training data · Not for real payments',
  },
};
