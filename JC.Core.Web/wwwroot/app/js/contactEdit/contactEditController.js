define(["app", "js/contacts/contactModel", "js/contactEdit/contactEditView"], function(app, Contact, View) {

	var contact = null;
	var state = {
		isNew: false
	};
	var bindings = [{
		element: '.contact-delete-button',
		event: 'click',
		handler: deleteContact
	}];

	function init(query){
		var contacts = JSON.parse(localStorage.getItem("f7Contacts"));
		console.log(query);
		console.log("输出id:"+query.id);
		if (query && query.id) {
			contact = new Contact(_.find(contacts, { id: query.id }));
			state.isNew = false;
		}
		else {
			contact = new Contact({ isFavorite: query.isFavorite });
			state.isNew = true;
		}
		View.render({ model: contact, bindings: bindings, state: state, doneCallback: saveContact });
	}

	function deleteContact() {
		var delbtn=app.f7.actions.create({
			buttons:[
				{
					text: 'Delete Contact',
					red: true,
					onClick: function() {
						var contacts = JSON.parse(localStorage.getItem("f7Contacts"));
						_.remove(contacts, { id: contact.id });
						localStorage.setItem("f7Contacts", JSON.stringify(contacts));
						app.router.load('list'); // reRender main page view
						app.mainView.router.back("index.html", false);
						app.f7.popup.close();
					}
				},
				{
					text: 'Cancel',
					bold: true
				}
			]
		});
		delbtn.open();
	}

	function saveContact(inputValues) {
		contact.setValues(inputValues);
		if (!contact.validate()) {
			app.f7.dialog.alert("First name and last name are empty");
			return;
		}
		var contacts = JSON.parse(localStorage.getItem("f7Contacts"));
		if (!state.isNew) {
			_.remove(contacts, { id: contact.id });
		}
		contacts.push(contact);
		localStorage.setItem("f7Contacts", JSON.stringify(contacts));
		app.router.load('list'); // reRender main page view
		closePage();
	}

	function closePage() {
		if (!state.isNew) {
			app.mainView.router.navigate('contact', {id: contact.id});
		}
		else {
			app.mainView.router.navigate('contact.html?id=' + contact.id, false);
		}
		app.f7.popup.close();
	}

	return {
		init: init
	};
});