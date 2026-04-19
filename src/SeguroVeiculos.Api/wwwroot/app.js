const currency = new Intl.NumberFormat('pt-BR', {
  style: 'currency',
  currency: 'BRL'
});

const percent = new Intl.NumberFormat('pt-BR', {
  style: 'percent',
  minimumFractionDigits: 2,
  maximumFractionDigits: 2
});

const fields = {
  quantidadeSeguros: document.querySelector('#quantidadeSeguros'),
  mediaValorVeiculo: document.querySelector('#mediaValorVeiculo'),
  mediaTaxaRisco: document.querySelector('#mediaTaxaRisco'),
  mediaPremioRisco: document.querySelector('#mediaPremioRisco'),
  mediaPremioPuro: document.querySelector('#mediaPremioPuro'),
  mediaPremioComercial: document.querySelector('#mediaPremioComercial'),
  status: document.querySelector('#status')
};

async function loadReport() {
  fields.status.textContent = 'Carregando relatorio...';

  try {
    const response = await fetch('/api/relatorios/medias-seguros');

    if (!response.ok) {
      throw new Error('Falha ao carregar relatorio.');
    }

    const report = await response.json();

    fields.quantidadeSeguros.textContent = report.quantidadeSeguros;
    fields.mediaValorVeiculo.textContent = currency.format(report.mediaValorVeiculo);
    fields.mediaTaxaRisco.textContent = percent.format(report.mediaTaxaRisco);
    fields.mediaPremioRisco.textContent = currency.format(report.mediaPremioRisco);
    fields.mediaPremioPuro.textContent = currency.format(report.mediaPremioPuro);
    fields.mediaPremioComercial.textContent = currency.format(report.mediaPremioComercial);
    fields.status.textContent = 'Relatorio atualizado.';
  } catch (error) {
    fields.status.textContent = error.message;
  }
}

document.querySelector('#refresh').addEventListener('click', loadReport);
loadReport();
