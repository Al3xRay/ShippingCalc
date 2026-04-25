var weightInput = document.getElementById('weight');
var countrySelect = document.getElementById('country');
var btnCalculate = document.getElementById('btn-calculate');
var btnClear = document.getElementById('btn-clear');
var resultCard = document.getElementById('result-card');
var ratesGrid = document.getElementById('rates-grid');

function getSelectedUnit() {
    var radios = document.querySelectorAll('input[name="unit"]');
    for (var i = 0; i < radios.length; i++) {
        if (radios[i].checked) {
            return parseInt(radios[i].value);
        }
    }
    return 0;
}

function loadCountries() {
    fetch('/api/countries')
        .then(function(res) {
            if (!res.ok) throw new Error('HTTP ' + res.status);
            return res.json();
        })
        .then(function(countries) {
            for (var i = 0; i < countries.length; i++) {
                var c = countries[i];
                var opt = document.createElement('option');
                opt.value = c.code;
                opt.textContent = c.name;
                opt.setAttribute('data-rate', c.ratePerKg);
                countrySelect.appendChild(opt);
            }

            ratesGrid.innerHTML = '';
            for (var j = 0; j < countries.length; j++) {
                var country = countries[j];
                var card = document.createElement('div');
                card.className = 'rate-card';
                card.innerHTML = '<div class="rate-card-code">' + country.code + '</div>'
                    + '<div class="rate-card-name">' + country.name + '</div>'
                    + '<div class="rate-card-rate">$' + parseFloat(country.ratePerKg).toFixed(2)
                    + ' <span class="rate-card-unit">USD/kg</span></div>';
                ratesGrid.appendChild(card);
            }
        })
        .catch(function(err) {
            console.error('Error cargando países:', err);
        });
}

function validate() {
    var ok = true;

    var w = parseFloat(weightInput.value);
    if (!weightInput.value || isNaN(w) || w <= 0) {
        setError('error-weight', 'El peso debe ser un número mayor a 0.');
        weightInput.classList.add('has-error');
        ok = false;
    } else {
        clearError('error-weight');
        weightInput.classList.remove('has-error');
    }

    if (!countrySelect.value) {
        setError('error-country', 'Debe seleccionar un país de destino.');
        countrySelect.classList.add('has-error');
        ok = false;
    } else {
        clearError('error-country');
        countrySelect.classList.remove('has-error');
    }

    return ok;
}

function setError(id, msg) {
    var el = document.getElementById(id);
    if (el) {
        el.textContent = msg;
    }
}

function clearError(id) {
    var el = document.getElementById(id);
    if (el) {
        el.textContent = '';
    }
}

function calculate() {
    if (!validate()) return;

    btnCalculate.disabled = true;
    btnCalculate.innerHTML = '<span class="loading-spinner"></span> Calculando…';

    var payload = {
        weight: parseFloat(weightInput.value),
        unit: getSelectedUnit(),
        countryCode: countrySelect.value
    };

    fetch('/api/shipping/calculate', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(payload)
    })
    .then(function(res) {
        if (!res.ok) {
            return res.json().then(function(err) {
                throw new Error(err.error || 'Error ' + res.status);
            });
        }
        return res.json();
    })
    .then(function(data) {
        showResult(data);
    })
    .catch(function(err) {
        setError('error-weight', err.message);
    })
    .finally(function() {
        btnCalculate.disabled = false;
        btnCalculate.innerHTML = '<span class="btn-icon">➜</span> Calcular';
    });
}

function showResult(data) {
    document.getElementById('r-weight').textContent = data.originalWeight + ' ' + data.originalUnit;

    var rowKgEquiv = document.getElementById('row-kg-equiv');
    if (data.originalUnit.toLowerCase() === 'lb') {
        document.getElementById('r-weight-kg').textContent = data.weightInKg + ' kg';
        rowKgEquiv.hidden = false;
    } else {
        rowKgEquiv.hidden = true;
    }

    document.getElementById('r-country').textContent = data.countryName;
    document.getElementById('r-rate').textContent = '$' + data.ratePerKg.toFixed(2) + ' USD/kg';
    document.getElementById('r-total').textContent = '$' + data.totalCost.toFixed(2) + ' USD';

    resultCard.hidden = false;
    resultCard.scrollIntoView({ behavior: 'smooth', block: 'nearest' });
}

function clearForm() {
    weightInput.value = '';
    countrySelect.value = '';
    document.getElementById('unit-kg').checked = true;

    weightInput.classList.remove('has-error');
    countrySelect.classList.remove('has-error');
    clearError('error-weight');
    clearError('error-country');

    resultCard.hidden = true;
}

btnCalculate.addEventListener('click', calculate);
btnClear.addEventListener('click', clearForm);

weightInput.addEventListener('keydown', function(e) {
    if (e.key === 'Enter') calculate();
});

loadCountries();
