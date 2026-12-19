/* The header search (Components/SearchBox). Works as a plain form when this file does not run. */
$(function () {
    'use strict';
    var form = $('#small-search-box-form'), input = $('#small-searchterms'), set = form.data();
    if (!form.length || !$.ui || !$.ui.autocomplete) return;
    var min = Math.max(1, set.min || 0), cache = {}, fixed = {};

    function page(term) { return form.attr('action') + '?q=' + encodeURIComponent(term); }
    function words(list, group) { return list.map(function (word) { return { label: word, url: page(word), group: group, recent: group === set.textRecent }; }); }
    function popular(title, not) { return words(set.popular.filter(function (word) { return !not || not.indexOf(word.toLowerCase()) < 0; }), title); }
    // many people write the last letter of شوكولاتة as ه
    function respell(term) { return term.replace(/ه(?=\s|$)/g, 'ة'); }

    function start(show) {
        if (!set.history) return show(popular(set.textPopular));
        $.getJSON(set.history).done(function (data) {
            var mine = (data || []).map(function (item) { return item.label; }).slice(0, 4);
            show(words(mine, set.textRecent).concat(popular(set.textPopular, mine.map(function (word) { return word.toLowerCase(); }))));
        }).fail(function () { show(popular(set.textPopular)); });
    }
    function find(term, show) {
        $.getJSON(set.products, { term: term, categoryId: form.find('select[name=cid]').val() || 0 }).done(function (data) { show(data || []); }).fail(function () { show(null); });
    }
    function products(term, show) {
        var key = term + '|' + (form.find('select[name=cid]').val() || '');
        function done(found, used) {
            if (!found) return show([]);
            fixed[term] = found.length ? used : term;
            cache[key] = found.length
                ? found.map(function (item) { return { label: item.label, url: item.producturl, picture: item.productpictureurl }; }).concat({ label: set.textAll, url: page(used), all: true })
                : popular(set.textNone);
            show(cache[key]);
        }
        if (cache[key]) return show(cache[key]);
        find(term, function (found) {
            var other = respell(term);
            if (found && !found.length && other !== term) find(other, function (again) { done(again, other); });
            else done(found, term);
        });
    }

    input.autocomplete({
        delay: 250,
        minLength: 0,
        appendTo: form,
        classes: { 'ui-autocomplete': 'yt-suggest' },
        source: function (request, show) {
            var term = request.term.trim().toLowerCase();
            if (!term) start(show);
            else if (term.length < min || !set.products) show([]);
            else products(term, show);
        },
        focus: function () { return false; },
        select: function (event, ui) { location.href = ui.item.url; return false; }
    });

    var list = input.autocomplete('instance');
    list.menu.option('items', '> .yt-suggest__item');
    list._renderMenu = function (ul, items) {
        var group;
        items.forEach(function (item) {
            if (item.group && item.group !== group) $('<li class="yt-suggest__title" role="presentation">').text(group = item.group).appendTo(ul);
            list._renderItemData(ul, item);
        });
    };
    list._renderItem = function (ul, item) {
        var link = $('<a tabindex="-1">').attr('href', item.url);
        if (item.picture) link.append($('<img alt="" width="46" height="46">').attr('src', item.picture));
        link.append($('<span>').text(item.label));
        var li = $('<li class="yt-suggest__item">').toggleClass('is-word', !!item.group && !item.recent).toggleClass('is-all', !!item.all).append(link);
        if (item.recent)
            $('<button type="button" tabindex="-1">').attr('aria-label', set.textRemove + ' ' + item.label).text('×').on('click', function (e) {
                e.stopPropagation();
                var data = { term: item.label };
                addAntiForgeryToken(data);
                $.post(set.forget, data, function () { input.autocomplete('search', ''); });
            }).appendTo(li);
        return li.appendTo(ul);
    };
    input.on('focus click', function () { if (!list.menu.element.is(':visible')) input.autocomplete('search', input.val()); });

    form.on('submit', function (e) {
        var term = input.val().trim();
        if (!term) { e.preventDefault(); input.trigger('focus'); return; }
        input.val(fixed[term.toLowerCase()] || term);
        if (Number(form.find('select[name=cid]').val())) form.append('<input type="hidden" name="advs" value="true"><input type="hidden" name="isc" value="true">');
    });
});
