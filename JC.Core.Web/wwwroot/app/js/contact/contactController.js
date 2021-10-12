define(["app","js/contact/contactView", "js/contacts/contactModel"], function(app, ContactView, Contact) {
	var $$ = Dom7;
	var contact = null;
	var bindings = [{
		element: '.contact-edit-link',
		event: 'click',
		handler: runEditMode
	}];

	function init(query){
		$$.ajax(app.postUrl+'AppUser/Login', { LoginName:'admin', Password: '111111'} ,function(data){
			console.log(data);
		});
		var contacts = JSON.parse(localStorage.getItem("f7Contacts"));
		console.log("query====="+query);
		console.log("我是id:"+app.f7.request('id'));
		if (query && query.id) {
			contact = new Contact(_.find(contacts, { id: query.id }));
		}
		ContactView.render({
			model: contact,
			bindings: bindings
		});
	}

	function runEditMode() {
		app.router.load('contactEdit', {id: contact.id });
	}

	return {
		init: init
	};
});