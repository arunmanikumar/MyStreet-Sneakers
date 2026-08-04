import {
    Outlet,
    Link
}
from "react-router-dom";


function App(){

return (

<div className="min-h-screen bg-gray-100">


<header className="bg-black text-white p-4">

<h1 className="text-2xl font-bold">
MyStreet Sneakers
</h1>


<nav className="mt-3">

<Link
className="mr-4"
to="/">
Home
</Link>


</nav>


</header>


<main className="p-6">

<Outlet/>

</main>


</div>

);

}


export default App;